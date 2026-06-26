# Personalization Engine

A personalization recommendation engine. **v0 is the schema editor**: define the fields of a
domain (starting with Movies) entirely through the UI. See [`CONTEXT.md`](./CONTEXT.md) for the
domain glossary and [`docs/adr/`](./docs/adr) for the key decisions.

## Stack

- **`server/`** — ASP.NET Core (.NET 10) minimal API + EF Core + Npgsql
- **`client/`** — React + Vite + TypeScript + Tailwind (TanStack Query)
- **Postgres** via Docker Compose (host port `5433` to avoid colliding with a local Postgres)

## Prerequisites

- .NET 10 SDK
- Node 20+
- Docker (for Postgres and the API integration tests)

## Run

```bash
# 1. Start Postgres
docker compose up -d

# 2. Start the API on http://localhost:5083 (applies migrations + seeds the Movies domain)
dotnet run --project server/src/Api --launch-profile http

# 3. Start the web client on http://localhost:5173 (proxies /api to the server)
npm --prefix client run dev
```

Then open http://localhost:5173.

## Test

```bash
dotnet test server/tests/Api.Tests
```

API integration tests run against a real Postgres spun up via Testcontainers, so **Docker must
be running**.

## Lint & format

```bash
# Client (oxlint)
npm --prefix client run lint

# Server (dotnet format, driven by .editorconfig)
dotnet format server/Server.sln                       # apply fixes
dotnet format server/Server.sln --verify-no-changes   # CI gate (non-zero if unformatted)
```

## Git hooks

A pre-commit hook (`.githooks/pre-commit`) runs the client lint + typecheck and the API
test suite before each commit. Enable it once per clone:

```bash
git config core.hooksPath .githooks
```

The API tests use Testcontainers, so **Docker must be running** when you commit. Bypass for a
single commit with `git commit --no-verify`.

## API contract

| Method | Route | Purpose |
|--------|-------|---------|
| `GET` | `/api/domains` | List domains |
| `GET` | `/api/domains/{id}/schema` | A domain's fields |
| `POST` | `/api/domains/{id}/schema/fields` | Add a field `{ name, type }` |
| `DELETE` | `/api/domains/{id}/schema/fields/{fieldId}` | Remove a field |
| `GET` | `/api/domains/{id}/items` | A domain's items with their current rating |

Supported field types: `text`, `long_text`, `integer`, `decimal`, `list_text`.
