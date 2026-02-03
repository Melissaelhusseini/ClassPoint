# routes/slides.py
from flask import Blueprint, request, jsonify
from db import SessionLocal
from models import Slides, Choice
from datetime import datetime
import pytz

bp = Blueprint('slides', __name__)
lebanon_tz = pytz.timezone('Asia/Beirut')


@bp.route('/api/slides/add', methods=['POST'])
def add_slide():
    session = SessionLocal()
    try:
        data = request.get_json()

        # 1️⃣ Create the slide
        slide = Slides(
            class_id=data.get('class_id'),
            slide_number=data.get('slide_number'),
            question_text=data.get('question_text'),
            question_type=data.get('question_type'),
            num_choices=data.get('num_choices'),
            allow_multiple=data.get('allow_multiple', False),
            has_correct_answer=data.get('has_correct_answer', False),
            correct_choices=data.get('correct_choices'),
            created_at=datetime.now(lebanon_tz)
        )
        session.add(slide)
        session.flush()  # flush to get slide_id before inserting choices

        # 2️⃣ Handle new JSON format (list of dict choices)
        choices_data = data.get("choices", [])
        for choice_data in choices_data:
            # Extract fields safely
            label = choice_data.get("label")
            text = choice_data.get("text")
            is_correct = choice_data.get("is_correct", False)

            # Only add if text is not empty
            if text and isinstance(text, str):
                choice = Choice(
                    slide_id=slide.slide_id,
                    label=label,
                    text=text,
                    is_correct=is_correct
                )
                session.add(choice)

        session.commit()
        return jsonify({"slide_id": slide.slide_id}), 200

    except Exception as e:
        session.rollback()
        return jsonify({"error": str(e)}), 500

    finally:
        session.close()

