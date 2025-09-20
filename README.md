EMS Fullstack — Improved Scaffold (v2)
=====================================
What's included
- backend/: ASP.NET Web API (.NET 7+) with JWT auth, EF Core (Pomelo MySQL), layered architecture (Controllers, Services, Data, DTOs)
- frontend/: React + TypeScript (Vite) with Login, Employee List, Employee Form, Attendance, Reports pages
- docker-compose.yml to run backend, frontend, MySQL, and Adminer (phpMyAdmin alternative)
- seed.sql to create DB and sample data

Quick start (Docker Compose)
1. Install Docker and Docker Compose.
2. Copy `.env.example` to `.env` and edit secrets if needed.
3. Run: docker compose up --build
4. Backend will be at http://localhost:5000 and frontend at http://localhost:3000

If you prefer local dev without Docker:
- Backend: cd backend; dotnet restore; dotnet run
- Frontend: cd frontend; npm install; npm run dev

Want further enhancements? I can:
- Add server-side PDF/Excel report generation endpoints
- Add role-based admin panel and user management
- Add unit tests and CI
