---
status: accepted
---

# Items have a structural `name` column, separate from JSONB attributes

## Context

ADR 0001 stores an item's data as flexible JSONB `attributes`, validated against the domain's user-defined fields — "the flexible part is a single column." But every item, in every domain, needs a human-readable label: for list views, the upcoming recommendation flow, and debugging in `psql`. Relying on a per-domain field to be that label (e.g. the Movies `title` field) forces generic code to know *which* field is the label, per domain.

## Decision

Give `items` a first-class `name` column (`varchar`, `NOT NULL`) alongside the flexible `attributes` JSONB. `name` is structural — present on every item in every domain, and **not** part of the user-editable schema (it is not a `fields` row). It is a **label, not an identifier**: not unique, so two items may share a name. The Movies `title` field is removed; the item's `name` carries the title.

## Rationale

A universal label that generic code (the recommendation flow, any item list) can depend on without schema-awareness, and that the database can enforce as `NOT NULL` and sort/query directly. This keeps ADR 0001's flexible/structured split but acknowledges that a small set of columns (`name`, timestamps) are structural to every item rather than schema-defined.

## Considered options

- **`name` as a first-class `NOT NULL` column (chosen)** — universal, enforceable, queryable; one column promoted out of JSONB.
- **`name` as a conventional field inside `attributes`** — rejected: generic code must know the label field per domain, the database can't enforce its presence, and sorting/filtering on it means indexing into JSONB.
- **`name` as a unique identity key** — rejected: names aren't unique (remakes, re-used job titles), and item identity/dedup is a separate, deferred decision (see Consequences).
- **Keep the per-domain `title` field as the label** — rejected: not universal — a Jobs item has no title.

## Consequences

Every item write must supply a `name`. `name` is **not** unique, so it is not a dedup key — **item identity/dedup remains an open decision deferred to the backfill.** This ADR introduces items together with the `ratings.item_id → items.id` foreign key promised by ADR 0003 (a clean add — `ratings` is empty), but item-level uniqueness is intentionally *not* added. The flexible-vs-structural boundary now includes `name`; promoting further universal columns later (e.g. an external id) is the same kind of decision and would amend this ADR.
