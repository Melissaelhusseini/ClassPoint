from flask import Blueprint, request, jsonify
from db import SessionLocal
from models import Response, Quiz
from .quiz import notify_class

responses_bp = Blueprint("responses", __name__, url_prefix="/")

@responses_bp.route("/submit", methods=["POST"])
def submit():
    data = request.json or {}
    quiz_id = data.get("quiz_id")
    student_name = data.get("student_name")
    selected_index = data.get("selected_index")
    if quiz_id is None or student_name is None or selected_index is None:
        return jsonify({"error":"quiz_id, student_name, selected_index required"}), 400
    db = SessionLocal()
    r = Response(quiz_id=quiz_id, student_name=student_name, selected_index=selected_index)
    db.add(r); db.commit(); db.refresh(r)
    # Get quiz to find class_code
    quiz = db.query(Quiz).filter_by(id=quiz_id).first()
    db.close()
    # notify class subscribers about response count update
    if quiz:
        notify_class(quiz.class_code, {"type":"response","quiz_id": quiz_id, "student": student_name, "selected": selected_index})
    return jsonify({"message":"response recorded"}), 201
