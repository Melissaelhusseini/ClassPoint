from flask import Blueprint, request, jsonify, render_template
from db import SessionLocal
from models import Slides, Choice, Classes, User, QuestionRun, RunResponse, ClassStudent
from datetime import datetime
from werkzeug.security import generate_password_hash
from models import Slides, Choice, Classes, User, QuestionRun, RunResponse, ClassStudent, RunSubmission
import pytz

bp = Blueprint('quiz_realtime', __name__)
lebanon_tz = pytz.timezone('Asia/Beirut')


# ==========================================
# FRONTEND PAGES
# ==========================================

@bp.route('/')
def home():
    return render_template('student_login.html')


@bp.route('/join')
def join_page():
    return render_template('join.html')


@bp.route('/student/dashboard/<class_code>')
def student_dashboard(class_code):
    return render_template('student_dashboard.html', class_code=class_code)

@bp.route('/student/login')
def student_login_page():
    return render_template('student_login.html')

@bp.route('/student/classes')
def student_classes_page():
    return render_template('student_classes.html')
# ==========================================
# START RUN - CLOSE PREVIOUS RUNS
# ==========================================

# Find this function in quiz_realtime.py and replace it:

@bp.route('/api/quiz/start_run', methods=['POST'])
def start_quiz_run():
    """
    Teacher clicks quiz button → creates new run.
    """
    session = SessionLocal()
    try:
        data = request.get_json()
        class_code = data.get('class_code')
        slide_id = data.get('slide_id')

        print(f"🎯 Start Run - Class: {class_code}, Slide: {slide_id}")

        if not class_code or not slide_id:
            return jsonify({"error": "Missing class_code or slide_id"}), 400

        # Get class
        class_obj = session.query(Classes).filter_by(
            class_code=class_code,
            status='active'
        ).first()

        if not class_obj:
            return jsonify({"error": "Class not found or inactive"}), 404

        # Verify slide exists
        slide = session.query(Slides).filter_by(slide_id=slide_id).first()
        if not slide:
            return jsonify({"error": f"Slide {slide_id} not found"}), 404

        # ✅ Close ALL previous open runs for this class
        previous_runs = session.query(QuestionRun).filter_by(
            class_id=class_obj.class_id,
            status='open'
        ).all()

        for run in previous_runs:
            run.status = 'closed'
            if run.started_at:
                # ✅ FIXED: Ensure both datetimes are timezone-aware
                now = datetime.now(lebanon_tz)

                # Make started_at timezone-aware if it's naive
                if run.started_at.tzinfo is None:
                    started_at_aware = lebanon_tz.localize(run.started_at)
                else:
                    started_at_aware = run.started_at

                run.closed_at = now
                duration = (now - started_at_aware).total_seconds()
                run.duration_seconds = int(duration)
            print(f"⏸️ Closed previous run: {run.run_id}")

        session.commit()

        # ✅ Create new run with EXPLICIT timezone-aware timestamp
        now = datetime.now(lebanon_tz)
        new_run = QuestionRun(
            slide_id=slide_id,
            class_id=class_obj.class_id,
            status='open',
            started_at=now,
            total_responses=0
        )
        session.add(new_run)
        session.commit()

        print(f"✅ Created run {new_run.run_id} at {now.isoformat()}")

        return jsonify({
            "success": True,
            "message": "Quiz run started",
            "run_id": new_run.run_id,
            "class_id": class_obj.class_id,
            "started_at": now.isoformat()
        }), 200

    except Exception as e:
        session.rollback()
        print(f"❌ Error in start_quiz_run: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()

# ==========================================
# STUDENT GET ACTIVE RUN
# ==========================================

@bp.route('/api/quiz/active_run/<class_code>', methods=['GET'])
def get_active_run_for_students(class_code):
    """
    Students poll this to get current open run.
    """
    session = SessionLocal()
    try:
        # Get class
        class_obj = session.query(Classes).filter_by(
            class_code=class_code,
            status='active'
        ).first()

        if not class_obj:
            return jsonify({"run": None}), 200

        # Find open run
        run = session.query(QuestionRun).filter_by(
            class_id=class_obj.class_id,
            status='open'
        ).order_by(QuestionRun.started_at.desc()).first()

        if not run:
            return jsonify({"run": None}), 200

        # Get slide and choices
        slide = session.query(Slides).filter_by(slide_id=run.slide_id).first()
        choices = session.query(Choice).filter_by(
            slide_id=slide.slide_id
        ).order_by(Choice.label).all()

        return jsonify({
            "run": {
                "run_id": run.run_id,
                "slide_id": run.slide_id,
                "question_text": slide.question_text,
                "question_type": slide.question_type,
                "allow_multiple": slide.allow_multiple,
                "choices": [
                    {
                        "choice_id": c.choice_id,
                        "label": c.label,
                        "text": c.text
                    }
                    for c in choices
                ]
            }
        }), 200

    except Exception as e:
        print(f"âŒ Error in get_active_run: {str(e)}")
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


# ==========================================
# âœ… FIX: SUBMIT ANSWER WITH BETTER DUPLICATE CHECK
# ==========================================
@bp.route('/api/quiz/submit_run', methods=['POST'])
def submit_quiz_run_answer():
    """
    Student submits answer to an active run.
    Supports both single and multiple choice answers.
    Prevents duplicate submissions using run_submissions table.
    """
    session = SessionLocal()
    try:
        data = request.get_json()
        run_id = data.get('run_id')
        student_id = data.get('student_id')

        # Support both single choice_id and multiple choice_ids
        choice_id = data.get('choice_id')
        choice_ids = data.get('choice_ids')

        print(f"ðŸ“ Submit - Run: {run_id}, Student: {student_id}, Choice: {choice_id}, Choices: {choice_ids}")

        if not all([run_id, student_id]):
            return jsonify({"error": "Missing run_id or student_id"}), 400

        # Must have either choice_id or choice_ids
        if choice_id is None and (choice_ids is None or len(choice_ids) == 0):
            return jsonify({"error": "Missing choice selection"}), 400

        # Verify run is still open
        run = session.query(QuestionRun).filter_by(
            run_id=run_id,
            status='open'
        ).first()

        if not run:
            return jsonify({"error": "Quiz closed or not found"}), 404

        # âœ… CRITICAL: Check if student has already submitted to this run
        existing_submission = session.query(RunSubmission).filter_by(
            run_id=run_id,
            student_id=student_id
        ).first()

        if existing_submission:
            print(f"âš ï¸ Student {student_id} already submitted for run {run_id}")
            return jsonify({
                "error": "Already submitted",
                "message": "You have already answered this question."
            }), 400

        # Determine which choices to save
        choices_to_save = []
        if choice_ids and len(choice_ids) > 0:
            choices_to_save = choice_ids
        elif choice_id is not None:
            choices_to_save = [choice_id]
        else:
            return jsonify({"error": "No choice selected"}), 400

        print(f"ðŸ’¾ Saving {len(choices_to_save)} choice(s): {choices_to_save}")

        # âœ… TRANSACTION: Record submission first, then save choices
        try:
            now = datetime.now(lebanon_tz)

            # 1ï¸âƒ£ Record that this student submitted to this run
            submission = RunSubmission(
                run_id=run_id,
                student_id=student_id,
                submitted_at=now
            )
            session.add(submission)
            session.flush()

            # 2ï¸âƒ£ Save each choice as a separate record
            for cid in choices_to_save:
                new_response = RunResponse(
                    run_id=run_id,
                    student_id=student_id,
                    choice_id=cid,
                    submitted_at=now
                )
                session.add(new_response)

            # 3ï¸âƒ£ Update total_responses count (unique students)
            unique_students = session.query(RunSubmission.student_id).filter_by(
                run_id=run_id
            ).distinct().count()

            run.total_responses = unique_students

            # Commit everything together
            session.commit()

            print(f"âœ… Submission recorded! Total students: {run.total_responses}")

            return jsonify({
                "success": True,
                "message": "Answer submitted successfully",
                "choices_saved": len(choices_to_save),
                "submission_id": submission.submission_id
            }), 200

        except Exception as e:
            session.rollback()
            print(f"âŒ Transaction failed: {str(e)}")
            raise

    except Exception as e:
        session.rollback()
        print(f"âŒ Error in submit_answer: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


# ==========================================
# âœ… FIX: OPTIMIZED LIVE STATS - LESS FLICKERING
# ==========================================
@bp.route('/api/quiz/run_live_stats/<int:run_id>', methods=['GET'])
def get_run_live_stats(run_id):
    """
    Real-time stats for ResponseViewerForm.
    âœ… OPTIMIZED: Returns stable data structure to prevent UI flickering
    """
    session = SessionLocal()
    try:
        run = session.query(QuestionRun).filter_by(run_id=run_id).first()
        if not run:
            return jsonify({"error": "Run not found"}), 404

        slide = session.query(Slides).filter_by(slide_id=run.slide_id).first()
        if not slide:
            return jsonify({"error": "Slide not found"}), 404

        # Get all choices for the slide (CONSISTENT ORDER)
        choices = session.query(Choice).filter_by(
            slide_id=slide.slide_id
        ).order_by(Choice.label).all()

        # Count unique students who responded
        unique_students = session.query(RunSubmission.student_id).filter_by(
            run_id=run_id
        ).distinct().count()

        # âœ… Build chart_data with CONSISTENT structure
        chart_data = []
        total_selections = 0

        for choice in choices:
            # Count selections for this choice
            count = session.query(RunResponse).filter_by(
                run_id=run_id,
                choice_id=choice.choice_id
            ).count()

            total_selections += count

            # Get student names who selected this choice
            student_rows = session.query(User.fullname).join(
                RunResponse, RunResponse.student_id == User.id
            ).filter(
                RunResponse.run_id == run_id,
                RunResponse.choice_id == choice.choice_id
            ).distinct().all()

            student_names = [r[0] for r in student_rows] if student_rows else []

            # Percentage based on unique students
            percentage = (count / unique_students * 100) if unique_students > 0 else 0

            chart_data.append({
                "choice_id": choice.choice_id,
                "label": choice.label,
                "text": choice.text,
                "count": count,
                "percentage": round(percentage, 1),
                "is_correct": bool(choice.is_correct) if choice.is_correct is not None else False,
                "student_names": student_names
            })

        # âœ… Calculate elapsed time properly with timezone awareness
        elapsed_seconds = 0
        if run.started_at:
            now = datetime.now(lebanon_tz)

            # Ensure started_at is timezone-aware
            if run.started_at.tzinfo is None:
                # If stored as naive datetime, localize it
                started_at_aware = lebanon_tz.localize(run.started_at)
            else:
                # Already timezone-aware
                started_at_aware = run.started_at

            # Calculate difference
            time_diff = (now - started_at_aware).total_seconds()
            elapsed_seconds = max(0, int(time_diff))  # âœ… Ensure non-negative

            print(
                f"â±ï¸ Timer: started={started_at_aware.isoformat()}, now={now.isoformat()}, elapsed={elapsed_seconds}s")

        return jsonify({
            "run_id": run_id,
            "status": run.status,
            "question_text": slide.question_text,
            "total_responses": total_selections,
            "unique_students": unique_students,
            "has_responses": unique_students > 0,
            "chart_data": chart_data,
            "started_at": run.started_at.isoformat() if run.started_at else None,
            "elapsed_seconds": elapsed_seconds,  # âœ… NEW: Pre-calculated elapsed time
            "allow_multiple": slide.allow_multiple,
            "server_time": datetime.now(lebanon_tz).isoformat()
        }), 200

    except Exception as e:
        print(f"âŒ Error in get_run_live_stats: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


@bp.route('/api/quiz/run_choice_students/<int:run_id>/<int:choice_id>', methods=['GET'])
def get_choice_students(run_id, choice_id):
    """Get list of students who selected a specific choice"""
    session = SessionLocal()
    try:
        rows = session.query(User.fullname).join(
            RunResponse, RunResponse.student_id == User.id
        ).filter(
            RunResponse.run_id == run_id,
            RunResponse.choice_id == choice_id
        ).distinct().all()

        student_names = [r[0] for r in rows]
        return jsonify({"students": student_names}), 200
    except Exception as e:
        print(e)
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


# ==========================================
# CLOSE RUN
# ==========================================

@bp.route('/api/quiz/deactivate/<int:run_id>', methods=['POST'])
def deactivate_quiz_run(run_id):
    """
    Close a quiz run and stop accepting responses.
    """
    session = SessionLocal()
    try:
        run = session.query(QuestionRun).filter_by(run_id=run_id).first()
        if not run:
            return jsonify({"error": "Run not found"}), 404

        if run.status == 'closed':
            return jsonify({"message": "Run already closed"}), 200

        # Calculate duration
        now = datetime.now(lebanon_tz)
        if run.started_at:
            if run.started_at.tzinfo is None:
                started_at_aware = lebanon_tz.localize(run.started_at)
            else:
                started_at_aware = run.started_at

            duration = (now - started_at_aware).total_seconds()
            run.duration_seconds = int(duration)

        run.status = 'closed'
        run.closed_at = now
        session.commit()

        print(f"âœ… Closed run {run_id}, duration: {run.duration_seconds}s")

        return jsonify({
            "success": True,
            "message": "Quiz closed successfully",
            "duration_seconds": run.duration_seconds
        }), 200

    except Exception as e:
        session.rollback()
        print(f"âŒ Error in deactivate_run: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


@bp.route('/api/class/current', methods=['GET'])
def get_current_class():
    """Get current active class info for PowerPoint overlay"""
    session = SessionLocal()
    try:
        current_class = session.query(Classes).filter_by(
            status='active'
        ).order_by(Classes.created_at.desc()).first()

        if not current_class:
            return jsonify({
                "class_code": "N/A",
                "student_count": 0
            }), 200

        student_count = session.query(ClassStudent).filter_by(
            class_id=current_class.class_id
        ).count()

        return jsonify({
            "class_code": current_class.class_code,
            "student_count": student_count,
            "class_id": current_class.class_id
        }), 200

    except Exception as e:
        print(f"âŒ Error in get_current_class: {str(e)}")
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()


@bp.route('/api/class/join', methods=['POST'])
def join_class():
    """Student joins class - with enhanced validation"""
    session = SessionLocal()
    try:
        data = request.get_json()
        class_code = data.get('class_code', '').strip().upper()
        student_id = data.get('student_id')

        print(f"🎓 Join Request - Code: {class_code}, Student ID: {student_id}")

        # ✅ Validation 1: Check required fields
        if not class_code or not student_id:
            return jsonify({"error": "Class code and student ID are required"}), 400

        # ✅ Validation 2: Verify student exists and has correct role
        student = session.query(User).filter_by(
            id=student_id,
            role='student'
        ).first()

        if not student:
            print(f"❌ Student {student_id} not found or not a student")
            return jsonify({
                "error": "Student account not found or invalid. Please re-login."
            }), 404

        print(f"✅ Student verified: {student.fullname} ({student.email})")

        # ✅ Validation 3: Check if class exists and is active
        class_obj = session.query(Classes).filter_by(
            class_code=class_code,
            status='active'
        ).first()

        if not class_obj:
            print(f"❌ Class {class_code} not found or inactive")
            return jsonify({
                "error": "Class not found or has been closed"
            }), 404

        print(f"✅ Class found: ID={class_obj.class_id}, Code={class_code}")

        # ✅ Validation 4: Check if already enrolled
        enrollment = session.query(ClassStudent).filter_by(
            class_id=class_obj.class_id,
            student_id=student_id
        ).first()

        if enrollment:
            print(f"ℹ️ Student already enrolled in class {class_obj.class_id}")
        else:
            # Create new enrollment
            enrollment = ClassStudent(
                class_id=class_obj.class_id,
                student_id=student_id
            )
            session.add(enrollment)
            print(f"✅ Enrolled student {student_id} in class {class_obj.class_id}")

        session.commit()

        return jsonify({
            "success": True,
            "message": "Successfully joined class",
            "class_id": class_obj.class_id,
            "class_code": class_code,
            "student_name": student.fullname
        }), 200

    except Exception as e:
        session.rollback()
        print(f"❌ Error in join_class: {str(e)}")
        import traceback
        traceback.print_exc()
        return jsonify({"error": "Failed to join class. Please try again."}), 500
    finally:
        session.close()

@bp.route('/api/quiz/get_latest_run/<int:slide_id>', methods=['GET'])
def get_latest_run(slide_id):
    """
    Get the most recent run for a specific slide (for View Responses button)
    """
    session = SessionLocal()
    try:
        # Find most recent run for this slide (prefer open, then closed)
        run = session.query(QuestionRun).filter_by(
            slide_id=slide_id
        ).order_by(QuestionRun.started_at.desc()).first()

        if not run:
            return jsonify({"error": "No run found for this slide"}), 404

        return jsonify({
            "run_id": run.run_id,
            "status": run.status,
            "started_at": run.started_at.isoformat() if run.started_at else None,
            "total_responses": run.total_responses or 0
        }), 200

    except Exception as e:
        print(f"âŒ Error in get_latest_run: {str(e)}")
        return jsonify({"error": str(e)}), 500
    finally:
        session.close()