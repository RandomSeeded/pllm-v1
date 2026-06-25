---
status: accepted
---

# Ratings reference items by id without a foreign key (for now)

## Context

v0 is the schema editor: the app models `domains` and `fields` but has no `items` table yet — items (the actual movies that conform to a domain's schema) are planned to live in Postgres with their flexible attributes in JSONB (see ADR 0001), but that table does not exist yet. We want to start capturing Netflix-style reactions (dislike / like / love) now, ahead of items, so the feedback signal is available when items and personalization land.

## Decision

Add a `ratings` table scoped to a `domain` (real FK, cascade delete) where the rated item is referenced by a bare `item_id` integer column **with no foreign key**. The reaction is a three-value enum (`dislike`/`like`/`love`) persisted as a lowercase string. A unique index on `(domain_id, item_id)` enforces one current reaction per item; re-rating updates that row. There is no `user_id` — v0 is single-user.

## Rationale

ADR 0001 commits to foreign keys "everywhere," and this is the deliberate exception: there is no `items` table to point `item_id` at yet, and an FK cannot reference a table that does not exist. Rather than block reactions on the whole items subsystem (dynamic JSONB storage, schema-conformance validation, ingestion), we persist the reaction signal now and wire `item_id` to an `items.id` FK in the migration that introduces items. Storing the reaction as a lowercase string (not an int) keeps the column self-describing in `psql` and consistent with the project's all-lowercase database identifiers.

## Considered options

- **Bare `item_id`, no FK (chosen)** — captures the signal now; one follow-up migration adds the FK when `items` exists.
- **Build the `items` table first** — rejected for v0: pulls the entire item-storage and schema-validation subsystem into a change that is meant to be just the ratings model.
- **Store the reaction as an `int` enum** — rejected: opaque in the database; the schema editor already favors human-readable varchars (field `type`), and the user inspects data directly in `psql`.
- **Per-user ratings (`user_id`)** — deferred: v0 is single-user, matching the existing field-uniqueness assumptions in the codebase.

## Consequences

`item_id` integrity is unenforced until items exist — a rating can reference an item id that has no backing row, so the ratings-to-items FK is a required follow-up (and a backfill/validation pass if any ratings are written before items land). When `user_id` is added, the uniqueness invariant becomes `(domain_id, item_id, user_id)` and the `(domain_id, item_id)` index must change with it.
