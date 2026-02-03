from .auth import auth_bp
from .slides import bp as slides_bp
from .classes import bp as classes_bp
from .quiz_realtime import bp as quiz_realtime_bp

def Mapper(app):
    app.register_blueprint(auth_bp)
    app.register_blueprint(slides_bp)
    app.register_blueprint(classes_bp)
    app.register_blueprint(quiz_realtime_bp)