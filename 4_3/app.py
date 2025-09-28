from flask import Flask, render_template_string
import requests
from datetime import datetime
import time

app = Flask(__name__)

SQUIGGLE_ENDPOINT = "https://api.squiggle.com.au/?q=standings"
TIMEOUT = 10  

def check_squiggle_status():
    try:
        start_time = time.time()
        response = requests.get(SQUIGGLE_ENDPOINT, timeout=TIMEOUT)
        response_time = round((time.time() - start_time) * 1000, 2)  
        
        if response.status_code == 200:
            return {
                'status': 'up',
                'status_code': response.status_code,
                'response_time': response_time,
                'timestamp': datetime.now().strftime('%Y-%m-%d %H:%M:%S')
            }
        else:
            return {
                'status': 'down',
                'status_code': response.status_code,
                'response_time': response_time,
                'timestamp': datetime.now().strftime('%Y-%m-%d %H:%M:%S'),
                'error': f'HTTP {response.status_code}'
            }
            
    except requests.exceptions.Timeout:
        return {
            'status': 'down',
            'timestamp': datetime.now().strftime('%Y-%m-%d %H:%M:%S'),
            'error': f'Timeout after {TIMEOUT} seconds'
        }
    except requests.exceptions.ConnectionError:
        return {
            'status': 'down',
            'timestamp': datetime.now().strftime('%Y-%m-%d %H:%M:%S'),
            'error': 'Connection error'
        }
    except Exception as e:
        return {
            'status': 'down',
            'timestamp': datetime.now().strftime('%Y-%m-%d %H:%M:%S'),
            'error': str(e)
        }

@app.route('/')
def index():
    """Main page showing Squiggle API status"""
    status_info = check_squiggle_status()
    
    template = """
    <!DOCTYPE html>
    <html>
    <head>
        <title>Squiggle API Status</title>
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <meta http-equiv="refresh" content="30">
        <style>
            body {
                font-family: Arial, sans-serif;
                text-align: center;
                margin: 50px;
            }
            .status-up {
                color: black;
                font-size: 2em;
            }
            .status-down {
                color: black;
                font-size: 2em;
            }
        </style>
    </head>
    <body>
        {% if status_info.status == 'up' %}
            <h1 class="status-up">🟢 Squiggle API is UP</h1>
        {% else %}
            <h1 class="status-down">🔴 Squiggle API is DOWN</h1>
        {% endif %}
    </body>
    </html>
    """
    
    return render_template_string(template, status_info=status_info, endpoint=SQUIGGLE_ENDPOINT)

@app.route('/api/status')
def api_status():
    return check_squiggle_status()

if __name__ == '__main__':
    print(f"Squiggle API Down Detector starting...")
    print(f"Monitoring endpoint: {SQUIGGLE_ENDPOINT}")
    print(f"Web interface will be available at: http://localhost:3000")
    app.run(host='0.0.0.0', port=3000)