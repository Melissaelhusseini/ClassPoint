# ClassPoint

An interactive classroom system with a PowerPoint Add-in for teachers and a web dashboard for students.

---

## What's Inside

| Folder | Description |
|--------|-------------|
| `classpoint_backend` | Python Flask API server |
| `PPClassPointAddin` | PowerPoint Add-in (C# / Visual Studio) |
| `classpoint_db.sql` | PostgreSQL database file |

---

## How to Run

### 1. Database Setup

1. Install **PostgreSQL**
2. Create a database named `classpoint_db`
3. Import the SQL file:

```
psql -U postgres -d classpoint_db -f classpoint_db.sql
```

---

### 2. Backend Setup (Flask API)

1. Open `classpoint_backend` folder in **PyCharm** or terminal

2. Create virtual environment:
```
python -m venv .venv
```

3. Activate it:
```
.venv\Scripts\activate
```

4. Install requirements:
```
pip install -r requirements.txt
```

5. Run the server:
```
python app.py
```

Server runs at: `http://127.0.0.1:5000`

---

### 3. PowerPoint Add-in Setup

1. Open `PPClassPointAddin.sln` in **Visual Studio 2022**
2. Right-click solution → **Restore NuGet Packages**
3. Press **F5** to run
4. PowerPoint will open with the Add-in

---

## Login Credentials

### Teacher (PowerPoint Add-in)

| Email | Password |
|-------|----------|
| melissa@hotmail.com | 1234 |

### Students (Web Dashboard)

| Email | Password |
|-------|----------|
| alaa@school.edu.lb | 1234 |
| melissa@example.com | 1234 |

---

## Requirements

- Python 3.9+
- PostgreSQL 14+
- Visual Studio 2022
- Microsoft PowerPoint

---

## Authors

Melissa El Husseini // Alaa Bayram
