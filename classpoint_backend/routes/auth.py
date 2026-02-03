from flask import Blueprint, request, jsonify
from werkzeug.security import generate_password_hash, check_password_hash
from db import SessionLocal, Base, engine
from models import User

auth_bp = Blueprint("auth", __name__, url_prefix="/")

# create tables if missing
Base.metadata.create_all(bind=engine)

@auth_bp.route("/signup", methods=["POST"])
def signup():
    data = request.json or {}
    email = data.get("email")
    password = data.get("password")
    fullname = data.get("fullname")
    if not email or not password:
        return jsonify({"error":"email and password required"}), 400
    db = SessionLocal()
    if db.query(User).filter_by(email=email).first():
        db.close()
        return jsonify({"error":"email registered"}), 400
    user = User(email=email, password_hash=generate_password_hash(password), fullname=fullname)
    db.add(user); db.commit(); db.refresh(user); db.close()
    return jsonify({"message":"user created", "fullname": user.fullname}), 201


@auth_bp.route("/signin", methods=["POST"])
def signin():
    data = request.json or {}
    email = data.get("email")
    password = data.get("password")

    print(f"🔍 DEBUG: Login attempt for email: {email}")  # ✅ ADD THIS

    if not email or not password:
        return jsonify({"error": "email and password required"}), 400

    db = SessionLocal()
    user = db.query(User).filter_by(email=email).first()

    if not user:
        print(f"❌ DEBUG: User not found")  # ✅ ADD THIS
        db.close()
        return jsonify({"error": "invalid credentials"}), 401

    print(f"✅ DEBUG: User found - ID: {user.id}, Role: {user.role}")  # ✅ ADD THIS

    if not check_password_hash(user.password_hash, password):
        print(f"❌ DEBUG: Wrong password")  # ✅ ADD THIS
        db.close()
        return jsonify({"error": "invalid credentials"}), 401

    db.close()

    response_data = {
        "token": generate_password_hash(email + "##" + (user.fullname or ""))[:32],
        "fullname": user.fullname or "",
        "user_id": user.id,
        "email": user.email,
        "role": user.role
    }

    print(f"📤 DEBUG: Sending response: {response_data}")  # ✅ ADD THIS

    return jsonify(response_data), 200
