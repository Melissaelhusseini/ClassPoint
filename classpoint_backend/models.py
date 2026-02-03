from sqlalchemy import Column, Integer, String, TIMESTAMP, func, Text, ARRAY, Boolean, ForeignKey, CheckConstraint
from sqlalchemy.orm import relationship
from db import Base

class User(Base):
    __tablename__ = "users"

    id = Column(Integer, primary_key=True)
    email = Column(String(255), unique=True, nullable=False)
    password_hash = Column(String(255), nullable=False)
    fullname = Column(String(255))
    created_at = Column(TIMESTAMP, server_default=func.now())
    role = Column(String(10), CheckConstraint("role IN ('teacher', 'student')"), nullable=False)

    # relationship for enrolled classes (students only)
    classes = relationship("ClassStudent", back_populates="student")


class Quiz(Base):
    __tablename__ = "quizzes"
    id = Column(Integer, primary_key=True)
    owner_id = Column(Integer)
    class_code = Column(String(50))
    question = Column(Text)
    options = Column(ARRAY(Text))
    correct_index = Column(Integer)  # For single answer, use JSON for multiple
    allow_multiple = Column(Boolean, default=False)
    has_correct_answer = Column(Boolean, default=False)
    created_at = Column(TIMESTAMP, server_default=func.now())


class Response(Base):
    __tablename__ = "responses"
    response_id = Column(Integer, primary_key=True)
    slide_id = Column(Integer, nullable=False)
    class_id = Column(Integer, nullable=False)
    student_id = Column(Integer, nullable=False)
    choice_id = Column(Integer)
    short_answer = Column(Text)
    submitted_at = Column(TIMESTAMP, server_default=func.now())


class Classes(Base):
    __tablename__ = "classes"

    class_id = Column(Integer, primary_key=True)
    teacher_id = Column(Integer, ForeignKey("users.id", ondelete="CASCADE"), nullable=False)
    class_code = Column(String(10), unique=True, nullable=False)
    status = Column(String(10), CheckConstraint("status IN ('active', 'closed')"), default="active")
    created_at = Column(TIMESTAMP, server_default=func.now())
    ended_at = Column(TIMESTAMP, nullable=True)

    # relationship for enrolled students
    students = relationship("ClassStudent", back_populates="class_")

    def __repr__(self):
        return f"<Class id={self.class_id} code={self.class_code} status={self.status}>"


class ClassStudent(Base):
    __tablename__ = "class_students"

    class_id = Column(Integer, ForeignKey("classes.class_id", ondelete="CASCADE"), primary_key=True)
    student_id = Column(Integer, ForeignKey("users.id", ondelete="CASCADE"), primary_key=True)

    # relationships
    class_ = relationship("Classes", back_populates="students")
    student = relationship("User", back_populates="classes")


class Slides(Base):
    __tablename__ = "slides"

    slide_id = Column(Integer, primary_key=True)  # match DB: slide_id
    class_id = Column(Integer, ForeignKey("classes.class_id", ondelete="CASCADE"), nullable=False)
    slide_number = Column(Integer)
    question_text = Column(Text)
    question_type = Column(String(20), CheckConstraint("question_type IN ('multiple_choice', 'true_false', 'short_answer')"))
    num_choices = Column(Integer, default=None)        # ✅ match DB
    allow_multiple = Column(Boolean, default=False)
    has_correct_answer = Column(Boolean, default=False)
    correct_choices = Column(String(20), default=None)
    created_at = Column(TIMESTAMP, server_default=func.now())

    def __repr__(self):
        return f"<Slide id={self.slide_id} type={self.question_type} class_id={self.class_id}>"

class Choice(Base):
    __tablename__ = "choices"

    choice_id = Column(Integer, primary_key=True)
    slide_id = Column(Integer, ForeignKey("slides.slide_id", ondelete="CASCADE"), nullable=False)
    label = Column(String(1), nullable=False)  # 'A', 'B', 'C', ...
    text = Column(String(255), nullable=False)
    is_correct = Column(Boolean, default=False)


class QuestionRun(Base):
    __tablename__ = "question_runs"

    run_id = Column(Integer, primary_key=True)
    slide_id = Column(Integer, ForeignKey("slides.slide_id", ondelete="CASCADE"), nullable=False)
    class_id = Column(Integer, ForeignKey("classes.class_id", ondelete="CASCADE"), nullable=False)
    started_at = Column(TIMESTAMP, server_default=func.now(), nullable=False)
    closed_at = Column(TIMESTAMP)
    duration_seconds = Column(Integer)
    total_responses = Column(Integer, default=0)
    status = Column(String(10), CheckConstraint("status IN ('open', 'closed')"), default="open")

    slide = relationship("Slides")
    class_ = relationship("Classes")

class RunResponse(Base):
    __tablename__ = "run_responses"

    run_response_id = Column(Integer, primary_key=True)
    run_id = Column(Integer, ForeignKey("question_runs.run_id", ondelete="CASCADE"), nullable=False)
    student_id = Column(Integer, ForeignKey("users.id", ondelete="CASCADE"), nullable=False)
    choice_id = Column(Integer, ForeignKey("choices.choice_id", ondelete="CASCADE"))  # ✅ Can be null for short answer
    short_answer = Column(Text)  # For short answer questions
    submitted_at = Column(TIMESTAMP, server_default=func.now())

    # Relationships
    run = relationship("QuestionRun")
    student = relationship("User")
    choice = relationship("Choice")

    def __repr__(self):
        return f"<RunResponse run={self.run_id} student={self.student_id} choice={self.choice_id}>"

class RunSubmission(Base):
    __tablename__ = "run_submissions"

    submission_id = Column(Integer, primary_key=True)
    run_id = Column(Integer, ForeignKey("question_runs.run_id", ondelete="CASCADE"), nullable=False)
    student_id = Column(Integer, ForeignKey("users.id", ondelete="CASCADE"), nullable=False)
    submitted_at = Column(TIMESTAMP, server_default=func.now())

    # Relationships
    run = relationship("QuestionRun")
    student = relationship("User")

    def __repr__(self):
        return f"<RunSubmission run={self.run_id} student={self.student_id}>"