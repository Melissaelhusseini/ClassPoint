from flask import Flask
from flask_cors import CORS
import os

import logging
logging.getLogger('werkzeug').setLevel(logging.ERROR)
logging.getLogger('sqlalchemy.engine').setLevel(logging.WARNING)


app = Flask(__name__, template_folder='templates', static_folder='static')
CORS(app)

# Import and register routes
try:
    from routes import Mapper

    Mapper(app)
    print("✅ Routes registered successfully")
except Exception as e:
    print(f"❌ Error registering routes: {e}")
    import traceback

    traceback.print_exc()

if __name__ == "__main__":
    host = os.getenv("HOST", "127.0.0.1")
    port = int(os.getenv("PORT", 5000))
    print(f"🚀 Starting server on {host}:{port}")

    # Print all registered routes for debugging
    #print("\n📋 Registered routes:")
    #for rule in app.url_map.iter_rules():
    #    print(f"  {rule.endpoint}: {rule.rule} [{', '.join(rule.methods - {'HEAD', 'OPTIONS'})}]")
    #print()
    print(f"🌐 Server running at: http://{host}:{port}")

    app.run(host=host, port=port, debug=False)
