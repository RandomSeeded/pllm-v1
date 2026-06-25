---
status: accepted
---

# Decoupled React SPA and swappable HTTP API backend

## Context

The webapp could be built C#-end-to-end with Blazor, but that couples the UI to the .NET backend and its server-side runtime.

## Decision

Build the frontend as a standalone React SPA that talks to an ASP.NET Core HTTP API over a well-defined REST contract. The frontend has no knowledge of the backend's implementation — the HTTP contract is the only coupling. The repo is a monorepo: `server/` (the .NET API) and `client/` (the React SPA).

## Rationale

Keeping the HTTP contract as the sole coupling means the backend can be replaced later (for example with a Python service) without touching the frontend. Blazor was rejected specifically because it ties the UI to .NET and a server-side runtime, removing that optionality.

## Consequences

The API contract is a first-class artifact and must be kept explicit and stable — including the allowed field-type vocabulary. CORS must be configured between the client dev server and the API.
