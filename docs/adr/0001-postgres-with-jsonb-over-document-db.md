---
status: accepted
---

# Use Postgres with JSONB for item data, over a document database

## Context

The product lets users define and edit a domain's schema through the UI (e.g. movies, jobs), so item attributes are flexible and document-shaped. That flexibility raised the question of whether a document database (e.g. MongoDB) would fit better than Postgres.

## Decision

Use a single Postgres database. Store the schema as relational metadata (`domains`, `fields`) and store each item's flexible attributes in a JSONB column. No per-domain DDL runs at runtime — a schema edit is an `INSERT`/`DELETE` of a `fields` row, not an `ALTER TABLE`.

## Rationale

The flexible part of the system is a single column (an item's attributes), not the whole database. Everything else is rigidly relational: the schema editor is a relational-metadata CRUD feature, and the future feedback/personalization/analytics layers are join- and transaction-heavy (e.g. "items I haven't reacted to", "loves by genre", deleting a field atomically across schema and data). JSONB provides document flexibility exactly where it is needed while keeping joins, foreign keys, and ACID transactions everywhere else — in one engine, one query, one transaction. A document DB would force schemaless storage everywhere and push joins and referential integrity into application code, paying for flexibility in the ~90% of the system that is structured.

## Considered options

- **Postgres + JSONB (chosen)** — relational spine, document leaves.
- **Document DB (MongoDB)** — rejected: only the item-attributes corner is document-shaped; cross-collection `$lookup` and multi-document transactions are its weak spot and would be used heavily here. Its horizontal-scale advantage is irrelevant at current (single-user, small-catalog) scale.
- **Table-per-domain via runtime DDL** — rejected: runtime `ALTER TABLE` brings locks, elevated DB privileges, and a metadata-vs-physical sync burden, and fights the goal of generic multi-domain support.
- **EAV (one row per field value)** — rejected: stringly-typed and requires pivoting on every read; an anti-pattern at the ~7-field scale here.

## Consequences

Type and constraint enforcement on the attributes column is the application's responsibility (validated against the `fields` rows on write), not the database's. Vector similarity search (`pgvector`) remains available later for large-catalog candidate retrieval if needed.
