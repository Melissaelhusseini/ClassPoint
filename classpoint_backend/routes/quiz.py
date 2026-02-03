from flask import Blueprint, request, jsonify
from db import SessionLocal
from models import Quiz, Response
from collections import defaultdict
import uuid
import time
from datetime import datetime

quiz_bp = Blueprint("quiz", __name__, url_prefix="/")

# Enhanced pubsub with timers and response tracking
PUBSUB = defaultdict(list)
QUIZ_STATUS = {}  # quiz_id -> {is_active: bool, start_time, responses: []}


# quiz.py - Updated create_quiz function
@quiz_bp.route("/create_quiz", methods=["POST"])
def create_quiz():
    data = request.json or {}
    question = data.get("question")
    options = data.get("options") or []
    correct_index = data.get("correct_index")
    owner_id = data.get("owner_id")
    class_code = data.get("class_code") or str(uuid.uuid4())[:6].upper()
    allow_multiple = data.get("allow_multiple", False)
    has_correct_answer = data.get("has_correct_answer", False)

    if not question or not options:
        return jsonify({"error": "question and options required"}), 400

    # Convert boolean values properly
    if isinstance(allow_multiple, str):
        allow_multiple = allow_multiple.lower() == 'true'
    if isinstance(has_correct_answer, str):
        has_correct_answer = has_correct_answer.lower() == 'true'

    db = SessionLocal()
    try:
        q = Quiz(
            owner_id=owner_id,
            class_code=class_code,
            question=question,
            options=options,
            correct_index=correct_index,
            allow_multiple=bool(allow_multiple),
            has_correct_answer=bool(has_correct_answer)
        )
        db.add(q)
        db.commit()
        db.refresh(q)

        # Notify class about new quiz
        notify_class(class_code, {
            "type": "new_quiz",
            "quiz_id": q.id,
            "question": q.question,
            "options": q.options
        })

        return jsonify({
            "message": "quiz created",
            "quiz_id": q.id,
            "class_code": class_code
        })

    except Exception as e:
        db.rollback()
        return jsonify({"error": str(e)}), 500
    finally:
        db.close()


@quiz_bp.route("/quiz_status/<int:quiz_id>")
def quiz_status(quiz_id):
    status = QUIZ_STATUS.get(quiz_id, {})
    db = SessionLocal()
    responses = db.query(Response).filter_by(quiz_id=quiz_id).all()
    db.close()

    response_data = [
        {"student_name": r.student_name, "selected_index": r.selected_index}
        for r in responses
    ]

    return jsonify({
        "is_active": status.get("is_active", False),
        "response_count": len(responses),
        "responses": response_data,
        "elapsed_time": time.time() - status.get("start_time", time.time()) if status else 0
    })


@quiz_bp.route("/close_quiz/<int:quiz_id>", methods=["POST"])
def close_quiz(quiz_id):
    if quiz_id in QUIZ_STATUS:
        QUIZ_STATUS[quiz_id]["is_active"] = False

        db = SessionLocal()
        quiz = db.query(Quiz).filter_by(id=quiz_id).first()
        responses = db.query(Response).filter_by(quiz_id=quiz_id).all()
        db.close()

        # Notify class about quiz closure
        notify_class(quiz.class_code, {
            "type": "quiz_closed",
            "quiz_id": quiz_id,
            "summary": {
                "total_responses": len(responses),
                "elapsed_time": time.time() - QUIZ_STATUS[quiz_id]["start_time"]
            }
        })

        return jsonify({"message": "quiz closed", "total_responses": len(responses)})

    return jsonify({"error": "quiz not found"}), 404


@quiz_bp.route("/clear_responses/<int:quiz_id>", methods=["POST"])
def clear_responses(quiz_id):
    db = SessionLocal()
    try:
        # Delete responses
        db.query(Response).filter_by(quiz_id=quiz_id).delete()
        db.commit()

        # Reset quiz status
        if quiz_id in QUIZ_STATUS:
            QUIZ_STATUS[quiz_id] = {
                "is_active": True,
                "start_time": time.time(),
                "responses": []
            }

        db.close()
        return jsonify({"message": "responses cleared"})
    except Exception as e:
        db.rollback()
        db.close()
        return jsonify({"error": str(e)}), 500


def notify_class(class_code, payload):
    for queue in PUBSUB.get(class_code, []):
        queue.append(payload)


@quiz_bp.route("/events/<class_code>")
def events(class_code):
    from flask import Response
    def gen():
        q = []
        PUBSUB[class_code].append(q)
        try:
            while True:
                if q:
                    item = q.pop(0)
                    yield f"data: {jsonify(item).get_data(as_text=True)}\n\n"
                else:
                    yield "data: {}\n\n"  # Keep connection alive
        except GeneratorExit:
            PUBSUB[class_code].remove(q)

    return Response(gen(), mimetype="text/event-stream")