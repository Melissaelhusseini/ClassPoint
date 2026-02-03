import random, string
from flask import Blueprint, request, jsonify
from db import SessionLocal
from models import Classes, User, ClassStudent
from sqlalchemy import func
from datetime import datetime
import pytz

bp = Blueprint('classes', __name__)

# Lebanon timezone
lebanon_tz = pytz.timezone('Asia/Beirut')


def generate_class_code():
    return ''.join(random.choices(string.ascii_uppercase + string.digits, k=6))


@bp.route('/api/classes', methods=['POST'])
def create_class():
    session = SessionLocal()
    try:
        data = request.get_json()
        teacher_id = data['teacher_id']
        code = generate_class_code()

        new_class = Classes(
            teacher_id=teacher_id,
            class_code=code,
            status='active',
            created_at=datetime.now(lebanon_tz)
        )
        session.add(new_class)
        session.commit()

        return jsonify({"class_id": new_class.class_id, "class_code": new_class.class_code}), 200
    finally:
        session.close()


@bp.route('/api/class/current', methods=['GET'])
def get_current_class():
    session = SessionLocal()
    try:
        current_class = (
            session.query(Classes)
            .filter(Classes.status == 'active')
            .order_by(Classes.created_at.desc())
            .first()
        )

        if not current_class:
            return jsonify({"class_code": "N/A", "student_count": 0}), 200

        student_count = (
            session.query(func.count(ClassStudent.student_id))
            .filter(ClassStudent.class_id == current_class.class_id)
            .scalar()
        ) or 0

        return jsonify({
            "class_code": current_class.class_code,
            "student_count": student_count
        }), 200

    except Exception as e:
        print(f"[get_current_class] Error: {e}")
        return jsonify({"error": "Server error"}), 500
    finally:
        session.close()


@bp.route('/api/class/start', methods=['POST'])
def start_class():
    session = SessionLocal()
    try:
        data = request.get_json()
        teacher_id = data['teacher_id']

        # Generate class code
        code = generate_class_code()

        # Create new class with Lebanon time
        new_class = Classes(
            teacher_id=teacher_id,
            class_code=code,
            status='active',
            created_at=datetime.now(lebanon_tz)
        )
        session.add(new_class)
        session.commit()

        return jsonify({
            "class_id": new_class.class_id,
            "class_code": new_class.class_code,
            "status": new_class.status
        }), 200
    finally:
        session.close()


@bp.route('/api/class/close', methods=['POST'])
def close_class():
    session = SessionLocal()
    try:
        data = request.get_json()
        class_id = data['class_id']

        cls = session.query(Classes).filter_by(class_id=class_id).first()
        if not cls:
            return jsonify({"error": "Class not found"}), 404

        # Set status and end time to current Lebanon time
        cls.status = 'closed'
        cls.ended_at = datetime.now(lebanon_tz)

        session.commit()

        return jsonify({"message": "Class closed successfully"}), 200
    finally:
        session.close()


@bp.route('/api/student/available_classes', methods=['GET'])
def get_available_classes():
    """Get all active classes with teacher information"""
    session = SessionLocal()
    try:
        # Get all active classes with teacher info using JOIN
        active_classes = (
            session.query(Classes, User)
            .join(User, Classes.teacher_id == User.id)
            .filter(Classes.status == 'active')
            .all()
        )

        classes_list = [{
            'class_id': cls.class_id,
            'class_code': cls.class_code,
            'teacher_name': teacher.fullname or 'Unknown Teacher',
            'teacher_email': teacher.email,
            'created_at': cls.created_at.isoformat() if cls.created_at else None
        } for cls, teacher in active_classes]

        return jsonify({'classes': classes_list}), 200
    except Exception as e:
        print(f"[get_available_classes] Error: {e}")
        import traceback
        traceback.print_exc()
        return jsonify({'error': str(e)}), 500
    finally:
        session.close()


@bp.route('/api/student/verify/<int:student_id>', methods=['GET'])
def verify_student_exists(student_id):
    """Verify that a student account exists and is valid"""
    session = SessionLocal()
    try:
        student = session.query(User).filter_by(
            id=student_id,
            role='student'
        ).first()

        if not student:
            return jsonify({"error": "Student not found"}), 404

        return jsonify({
            "valid": True,
            "student_id": student.id,
            "fullname": student.fullname,
            "email": student.email
        }), 200

    except Exception as e:
        print(f"[verify_student] Error: {e}")
        return jsonify({"error": "Verification failed"}), 500
    finally:
        session.close()


@bp.route('/api/class/verify_enrollment/<class_code>/<int:student_id>', methods=['GET'])
def verify_enrollment(class_code, student_id):
    """Verify student is enrolled in the class"""
    session = SessionLocal()
    try:
        # Get class
        class_obj = session.query(Classes).filter_by(
            class_code=class_code,
            status='active'
        ).first()

        if not class_obj:
            return jsonify({"error": "Class not found"}), 404

        # Check enrollment
        enrollment = session.query(ClassStudent).filter_by(
            class_id=class_obj.class_id,
            student_id=student_id
        ).first()

        if not enrollment:
            return jsonify({"error": "Not enrolled"}), 403

        return jsonify({"enrolled": True}), 200

    except Exception as e:
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()