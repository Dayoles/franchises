# Franchises

Manage franchises, their branches and product stock.

## Requirements
.NET 8 SDK, Node 22, SQL Server / LocalDB (or SQLite), Docker (optional).

## Run with Docker
    cp .env.example .env
    docker compose up --build
Web: http://localhost:3000 · Swagger: http://localhost:5080/swagger

## Run locally
Backend (SQL Server by default; set `ConnectionStrings__SqlServer` to change it):

    cd backend/src/Franchises.Api
    dotnet run --urls http://localhost:5080

SQLite instead: set `Database__Provider=Sqlite` (bash: `export`, PowerShell: `$env:Database__Provider="Sqlite"`).

Frontend:

    cd frontend
    cp .env.example .env
    npm install
    npm run dev

## Migrations (SQL Server)
Create the first migration **before the first run**, then commit the `Migrations` folder.

    dotnet tool install --global dotnet-ef --version 8.0.11
    cd backend/src/Franchises.Api
    dotnet ef migrations add InitialCreate
    dotnet ef database update

If the app already created the database without migrations, drop it first (`dotnet ef database drop`).

## Tests
    dotnet test backend/tests/Franchises.Tests

## Architecture
Minimal API: `Endpoints` (HTTP), `Contracts` (DTOs and validation), `Data` (entities and EF Core). React + TypeScript with a typed client in `api.ts`.

| Method | Route |
|---|---|
| GET, POST | /api/franchises |
| GET, POST | /api/franchises/{franchiseId}/branches |
| GET, POST | /api/branches/{branchId}/products |
| PATCH | /api/products/{id}/stock |
