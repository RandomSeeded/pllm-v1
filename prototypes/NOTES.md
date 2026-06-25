# Prototype: Schema editor UI

**Question being answered:** What should the schema-editor screen look like and feel like —
specifically the six open UI considerations from the design session.

**Artifact:** `schema-editor.html` (throwaway, zero-dep, in-memory). Open it and switch
variants via the bottom bar or `?variant=1..4`. All variants share one schema, so adding a
field in one and switching shows how each renders the same state. "Show JSON" reveals the
`GET /schema` payload the contract will return.

## The four variants

| # | Name | Add interaction | Empty state | Delete | Type picker |
|---|------|-----------------|-------------|--------|-------------|
| 1 | Spreadsheet | Inline add-row at bottom of a dense table | Hint row inside the table | Inline "Delete? Yes/No" | Native dropdown |
| 2 | Guided cards | Modal dialog with descriptive type tiles | Big centered CTA | Confirmation modal | Tiles w/ examples |
| 3 | Form builder | Type-first: click a type in the palette, then name it | "Pick a type to start" in preview pane | Instant ✕ + undo | Palette of type chips |
| 4 | Minimal stacked | Inline "+ Add a field" that expands in place | Plain "No fields yet" | Instant ✕ + **undo toast** (no confirm) | Native dropdown |

## How each open consideration is exercised
- **Add interaction:** inline-row (1) vs modal (2) vs type-first palette (3) vs inline-expand (4)
- **Type picker / how `list<text>` reads:** shown as a friendly "Tags" label everywhere; plain dropdown (1,4) vs example-bearing tiles (2) vs chips (3)
- **Empty state:** four distinct treatments (the seeded Movies domain starts with zero fields, per decision A)
- **Delete affordance:** confirm-in-place (1) vs confirm-modal (2) vs instant+undo (3,4)
- **Switcher with one entry:** sidebar shows Movies active + a disabled "Jobs (soon)" + disabled "New domain" to signal the future shape
- **Error display:** duplicate-name / empty-name validation surfaces inline (1,3,4) and in-modal (2)

## VERDICT
**Chosen (2026-06-25): Variant 1 — Spreadsheet**, as the v0 base: dense table, inline add-row
at the bottom of the table, confirm-to-delete in place, native type dropdown. "For now" — open
to borrowing details later (e.g. type tiles from #2). Rebuild in React+Vite, then **delete this
prototype.**
