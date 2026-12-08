# STACK.md

## Project

DevTask Manager: a full-stack task manager MVP, a JWT-protected REST API with a React frontend, built as a CI/CD showcase.

## Kickoff Decisions

Recorded from the existing repository on 2026-12-08; no kickoff was run.

- Preset: web app. Project size: small (`docs/STACK.md`); no `docs/DESIGN.md` yet: the UI uses plain CSS without a design system.
- README: Brazilian Portuguese, detailed (architecture, JWT flow, pipeline).
- Tests: backend integration tests with xUnit; no frontend tests yet.
- CI: Azure Pipelines (build, test, publish artifacts); no deploy.

## Stack

- ASP.NET Core Web API with EF Core on SQLite: one self-contained API with no database server to install.
- JWT (HMAC-SHA256) through the `JwtBearer` middleware, with a single configured user.
- React + Vite + React Router + Axios for the frontend; the Vite dev server proxies `/api` to the backend.
- xUnit with `WebApplicationFactory` for integration tests.

## Sources

- Backend: `backend/DevTaskManager.Api.csproj`. Tests: `backend.Tests/DevTaskManager.Api.Tests.csproj`. Frontend: `frontend/package.json`. CI: `azure-pipelines.yml`.

## Commands

- Secrets, once, before the first `dotnet run`: `dotnet user-secrets set "Jwt:Key" <32+ characters>` and `dotnet user-secrets set "Auth:Password" <password>` in `backend/`. In production: `Jwt__Key` and `Auth__Password`.
- Tests: `dotnet test DevTaskManager.sln` (they set their own secrets).

## Conventions

- The JWT key and the login password never live in `appsettings*.json`: user-secrets in development, environment variables in production. The API refuses to start without them.
- The database is created and migrated at startup; schema changes go through EF Core migrations in `backend/Migrations/`.

## References

- Architecture, JWT flow and pipeline: `README.md`.
