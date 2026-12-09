# Student Fee Ledger

Production-minded full-stack application using **ASP.NET Core 10**, **PostgreSQL**, **Redis**, **React 18+**, and **TypeScript**.

## How to Run (Local Backend + Frontend with Dockerized DB/Redis)

```bash
# Clone
git clone YOUR_REPOSITORY_URL
cd StudentFeeLedger

# Configure
cp .env.example .env

# Start infrastructure (PostgreSQL + Redis)
docker compose up -d postgres redis

# Load environment variables
set -a
source .env
set +a

# Run backend
cd backend/src/StudentFeeLedger.API
dotnet run
```

In another terminal:

```bash
cd frontend
npm install
npm run dev
```

## Full-Stack Docker Compose

```bash
cp .env.example .env
docker compose up --build -d
```

## Endpoints
- **Frontend**: http://localhost:5173
- **Backend API**: http://localhost:9080/api/health
- **Swagger UI**: http://localhost:9080/swagger
- **Health Checks**: http://localhost:9080/health, `/health/live`, `/health/ready`

Additional report endpoint:

- `GET /api/branches/{branchId}/due-report` — returns the branch's outstanding due grouped by program.

## Testing

```bash
cd backend
dotnet test
```
