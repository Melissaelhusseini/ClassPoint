from flask import Blueprint, request, jsonify
from flask_socketio import emit
from db import SessionLocal
from models import QuestionRuns, RunResponses, Slides, Choice, ActivitySummary, User
from datetime import datetime
import pytz
from sqlalchemy import func
from extensions import socketio


bp = Blueprint('quiz_runs', __name__)
lebanon_tz = pytz.timezone('Asia/Beirut')


@bp.route('/api/quiz/start', methods=['POST'])
def start_quiz():
    """Start a new quiz run (teacher clicks button on slideshow)"""
    session = SessionLocal()
    try:
        data = request.get_json()
        slide_id = data.get('slide_id')
        class_id = data.get('class_id')

        # Create new quiz run
        new_run = QuestionRuns(
            slide_id=slide_id,
            class_id=class_id,
            started_at=datetime.now(lebanon_tz),
            status='open',
            total_responses=0
        )
        session.add(new_run)
        session.commit()

        # Get slide details with choices
        slide = session.query(Slides).filter_by(slide_id=slide_id).first()
        choices = session.query(Choice).filter_by(slide_id=slide_id).all()

        response_data = {
            "run_id": new_run.run_id,
            "slide_id": slide_id,
            "class_id": class_id,
            "question_text": slide.question_text,
            "question_type": slide.question_type,
            "choices": [
                {
                    "choice_id": c.choice_id,
                    "label": c.label,
                    "text": c.text,
                    "is_correct": c.is_correct
                } for c in choices
            ],
            "allow_multiple": slide.allow_multiple,
            "has_correct_answer": slide.has_correct_answer
        }

        return jsonify(response_data), 200

    except Exception as e:
        session.rollback()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


@bp.route('/api/quiz/submit', methods=['POST'])
def submit_response():
    """Student submits an answer"""
    session = SessionLocal()
    try:
        data = request.get_json()
        run_id = data.get('run_id')
        student_id = data.get('student_id')
        choice_id = data.get('choice_id')
        short_answer = data.get('short_answer')

        # Check if student already answered this run
        existing = session.query(RunResponses).filter_by(
            run_id=run_id,
            student_id=student_id
        ).first()

        if existing:
            return jsonify({"error": "Already submitted"}), 400

        # Create response
        response = RunResponses(
            run_id=run_id,
            student_id=student_id,
            choice_id=choice_id,
            short_answer=short_answer,
            submitted_at=datetime.now(lebanon_tz)
        )
        session.add(response)

        # Update total responses count
        run = session.query(QuestionRuns).filter_by(run_id=run_id).first()
        run.total_responses += 1

        session.commit()

        # Get updated stats
        stats = get_live_stats(session, run_id)

        return jsonify({
            "message": "Response submitted",
            "stats": stats
        }), 200

    except Exception as e:
        session.rollback()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


@bp.route('/api/quiz/live-stats/<int:run_id>', methods=['GET'])
def get_stats(run_id):
    """Get live statistics for a quiz run"""
    session = SessionLocal()
    try:
        stats = get_live_stats(session, run_id)
        return jsonify(stats), 200
    finally:
        session.close()


def get_live_stats(session, run_id):
    """Helper function to calculate live statistics"""
    run = session.query(QuestionRuns).filter_by(run_id=run_id).first()

    if not run:
        return {}

    # Get all responses for this run
    responses = session.query(RunResponses).filter_by(run_id=run_id).all()

    # Count responses per choice
    choice_counts = {}
    for resp in responses:
        if resp.choice_id:
            choice_counts[resp.choice_id] = choice_counts.get(resp.choice_id, 0) + 1

    # Get choices with correct answer info
    slide = session.query(Slides).filter_by(slide_id=run.slide_id).first()
    choices = session.query(Choice).filter_by(slide_id=slide.slide_id).all()

    chart_data = []
    for choice in choices:
        count = choice_counts.get(choice.choice_id, 0)
        percentage = (count / len(responses) * 100) if responses else 0

        chart_data.append({
            "choice_id": choice.choice_id,
            "label": choice.label,
            "text": choice.text,
            "count": count,
            "percentage": round(percentage, 1),
            "is_correct": choice.is_correct
        })

    # Calculate elapsed time
    elapsed_seconds = 0
    if run.closed_at:
        elapsed_seconds = int((run.closed_at - run.started_at).total_seconds())
    else:
        elapsed_seconds = int((datetime.now(lebanon_tz) - run.started_at).total_seconds())

    return {
        "run_id": run_id,
        "status": run.status,
        "total_responses": len(responses),
        "elapsed_seconds": elapsed_seconds,
        "chart_data": chart_data,
        "question_text": slide.question_text,
        "has_correct_answer": slide.has_correct_answer
    }


@bp.route('/api/quiz/close', methods=['POST'])
def close_quiz():
    """Close a quiz run (stop accepting responses)"""
    session = SessionLocal()
    try:
        data = request.get_json()
        run_id = data.get('run_id')

        run = session.query(QuestionRuns).filter_by(run_id=run_id).first()
        if not run:
            return jsonify({"error": "Run not found"}), 404

        run.status = 'closed'
        run.closed_at = datetime.now(lebanon_tz)

        # Calculate summary
        responses = session.query(RunResponses).filter_by(run_id=run_id).all()
        duration_seconds = int((run.closed_at - run.started_at).total_seconds())

        # Count correct/wrong
        correct_count = 0
        wrong_count = 0

        for resp in responses:
            if resp.choice_id:
                choice = session.query(Choice).filter_by(choice_id=resp.choice_id).first()
                if choice and choice.is_correct:
                    correct_count += 1
                else:
                    wrong_count += 1

        # Format summary text
        minutes = duration_seconds // 60
        seconds = duration_seconds % 60
        summary_text = f"{len(responses)} participants responded in {minutes}m {seconds}s"

        # Create or update summary
        summary = session.query(ActivitySummary).filter_by(run_id=run_id).first()
        if not summary:
            summary = ActivitySummary(
                run_id=run_id,
                participants=len(responses),
                average_time=duration_seconds,
                correct_count=correct_count,
                wrong_count=wrong_count,
                summary_text=summary_text
            )
            session.add(summary)
        else:
            summary.participants = len(responses)
            summary.average_time = duration_seconds
            summary.correct_count = correct_count
            summary.wrong_count = wrong_count
            summary.summary_text = summary_text

        session.commit()

        stats = get_live_stats(session, run_id)
        stats['summary'] = {
            "summary_text": summary_text,
            "correct_count": correct_count,
            "wrong_count": wrong_count
        }

        return jsonify(stats), 200

    except Exception as e:
        session.rollback()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


@bp.route('/api/quiz/responses/<int:run_id>/<string:choice_label>', methods=['GET'])
def get_students_by_choice(run_id, choice_label):
    """Get list of students who selected a specific choice"""
    session = SessionLocal()
    try:
        # Get choice by label
        run = session.query(QuestionRuns).filter_by(run_id=run_id).first()
        choice = session.query(Choice).filter_by(
            slide_id=run.slide_id,
            label=choice_label
        ).first()

        if not choice:
            return jsonify({"students": []}), 200

        # Get all responses for this choice
        responses = session.query(RunResponses, User).join(
            User, RunResponses.student_id == User.id
        ).filter(
            RunResponses.run_id == run_id,
            RunResponses.choice_id == choice.choice_id
        ).all()

        students = [
            {
                "student_id": user.id,
                "fullname": user.fullname,
                "submitted_at": resp.submitted_at.strftime("%H:%M:%S")
            }
            for resp, user in responses
        ]

        return jsonify({"students": students}), 200

    except Exception as e:
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()