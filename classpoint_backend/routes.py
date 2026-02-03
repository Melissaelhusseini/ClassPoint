from flask import Blueprint, render_template, request, jsonify
from db import SessionLocal
from models import User, Classes, ClassStudent, Slides, Choice, Response
from werkzeug.security import check_password_hash
import random
import string
from sqlalchemy import func

# Create Blueprint
api = Blueprint('api', __name__)


def generate_class_code():
    """Generate a random 6-character class code"""
    return ''.join(random.choices(string.ascii_uppercase + string.digits, k=6))


# Home route
@api.route('/')
def home():
    return render_template('student_login.html')


# Join page
@api.route('/join')
def join_page():
    return render_template('join.html')


# Student dashboard
@api.route('/student/dashboard/<class_code>')
def student_dashboard(class_code):
    return render_template('student_dashboard.html', class_code=class_code)


# API: Join class
@api.route('/api/join_class', methods=['POST'])
def join_class():
    session = SessionLocal()
    try:
        data = request.get_json()
        class_code = data.get('class_code', '').strip().upper()
        student_name = data.get('student_name', '').strip()

        print(f"[DEBUG] Attempting to join class: {class_code}")

        if not class_code or not student_name:
            return jsonify({'error': 'Class code and name are required'}), 400

        # Find the class
        class_obj = session.query(Classes).filter_by(
            class_code=class_code,
            status='active'
        ).first()

        if not class_obj:
            print(f"[DEBUG] Class not found: {class_code}")
            return jsonify({'error': 'Class not found or closed'}), 404

        print(f"[DEBUG] Class found: {class_obj.class_id}")

        return jsonify({
            'success': True,
            'class_code': class_code,
            'class_id': class_obj.class_id
        }), 200

    except Exception as e:
        print(f"[ERROR] join_class: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Get current slide for a class
@api.route('/api/class/<int:class_id>/current_slide', methods=['GET'])
def get_current_slide(class_id):
    session = SessionLocal()
    try:
        # Get the latest slide for this class
        slide = session.query(Slides).filter_by(
            class_id=class_id
        ).order_by(Slides.created_at.desc()).first()

        if not slide:
            return jsonify({'error': 'No slide found'}), 404

        # Get choices for this slide
        choices = session.query(Choice).filter_by(
            slide_id=slide.slide_id
        ).order_by(Choice.label).all()

        return jsonify({
            'slide_id': slide.slide_id,
            'slide_number': slide.slide_number,
            'question_text': slide.question_text,
            'question_type': slide.question_type,
            'allow_multiple': slide.allow_multiple,
            'choices': [{
                'choice_id': c.choice_id,
                'label': c.label,
                'text': c.text
            } for c in choices]
        }), 200

    except Exception as e:
        print(f"[ERROR] get_current_slide: {str(e)}")
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Submit response
@api.route('/api/response/submit', methods=['POST'])
def submit_response():
    session = SessionLocal()
    try:
        data = request.get_json()

        new_response = Response(
            slide_id=data['slide_id'],
            class_id=data['class_id'],
            student_id=data.get('student_id', 0),  # 0 for anonymous
            choice_id=data.get('choice_id'),
            short_answer=data.get('short_answer')
        )

        session.add(new_response)
        session.commit()

        return jsonify({
            'success': True,
            'response_id': new_response.response_id
        }), 200

    except Exception as e:
        session.rollback()
        print(f"[ERROR] submit_response: {str(e)}")
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Sign in
@api.route('/signin', methods=['POST'])
def signin():
    session = SessionLocal()
    try:
        data = request.get_json()
        email = data.get('email')
        password = data.get('password')

        user = session.query(User).filter_by(email=email).first()

        if not user or not check_password_hash(user.password_hash, password):
            return jsonify({'error': 'Invalid credentials'}), 401

        return jsonify({
            'user_id': user.id,
            'fullname': user.fullname,
            'email': user.email,
            'role': user.role
        }), 200

    except Exception as e:
        print(f"[ERROR] signin: {str(e)}")
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Start class
@api.route('/api/class/start', methods=['POST'])
def start_class():
    session = SessionLocal()
    try:
        data = request.get_json()
        teacher_id = data.get('teacher_id')

        class_code = generate_class_code()

        new_class = Classes(
            teacher_id=teacher_id,
            class_code=class_code,
            status='active'
        )

        session.add(new_class)
        session.commit()

        print(f"[DEBUG] Class created: {class_code} (ID: {new_class.class_id})")

        return jsonify({
            'class_id': new_class.class_id,
            'class_code': class_code
        }), 200

    except Exception as e:
        session.rollback()
        print(f"[ERROR] start_class: {str(e)}")
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Close class
@api.route('/api/class/close', methods=['POST'])
def close_class():
    session = SessionLocal()
    try:
        data = request.get_json()
        class_id = data.get('class_id')

        class_obj = session.query(Classes).filter_by(class_id=class_id).first()

        if class_obj:
            class_obj.status = 'closed'
            class_obj.ended_at = func.now()
            session.commit()
            return jsonify({'success': True}), 200

        return jsonify({'error': 'Class not found'}), 404

    except Exception as e:
        session.rollback()
        print(f"[ERROR] close_class: {str(e)}")
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Get current class info
@api.route('/api/class/current', methods=['GET'])
def get_current_class():
    session = SessionLocal()
    try:
        current_class = session.query(Classes).filter_by(
            status='active'
        ).order_by(Classes.created_at.desc()).first()

        if not current_class:
            return jsonify({'error': 'No active class'}), 404

        student_count = session.query(ClassStudent).filter_by(
            class_id=current_class.class_id
        ).count()

        return jsonify({
            'class_id': current_class.class_id,
            'class_code': current_class.class_code,
            'student_count': student_count
        }), 200

    except Exception as e:
        print(f"[ERROR] get_current_class: {str(e)}")
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


# API: Add slide
@api.route('/api/slides/add', methods=['POST'])
def add_slide():
    session = SessionLocal()
    try:
        data = request.get_json()

        new_slide = Slides(
            class_id=data['class_id'],
            slide_number=data['slide_number'],
            question_text=data['question_text'],
            question_type=data['question_type'],
            num_choices=data.get('num_choices'),
            allow_multiple=data.get('allow_multiple', False),
            has_correct_answer=data.get('has_correct_answer', False),
            correct_choices=data.get('correct_choices')
        )

        session.add(new_slide)
        session.flush()

        # Add choices
        if 'choices' in data:
            for choice_data in data['choices']:
                new_choice = Choice(
                    slide_id=new_slide.slide_id,
                    label=choice_data['label'],
                    text=choice_data['text'],
                    is_correct=choice_data.get('is_correct', False)
                )
                session.add(new_choice)

        session.commit()

        print(f"[DEBUG] Slide added: {new_slide.slide_id} for class {data['class_id']}")

        return jsonify({
            'success': True,
            'slide_id': new_slide.slide_id
        }), 200

    except Exception as e:
        session.rollback()
        print(f"[ERROR] add_slide: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()



def Mapper(app):
    """Register all routes"""
    app.register_blueprint(api)

