# Personalization Engine

A webapp that produces personalized recommendations across user-defined domains. Users define and edit each domain's schema entirely through the UI.

## Language

**Domain**:
An area that is subject to personalized recommendations, such as movies or jobs. Each domain has its own schema.
_Avoid_: category, vertical, space

**Schema**:
The set of fields that defines the structure of a domain. Edited entirely through the UI (currently: adding and deleting fields).
_Avoid_: model, type definition

**Field**:
A single named, typed attribute within a domain's schema (e.g. director, year, IMDB rating).
_Avoid_: column, property

**Item**:
A single entry within a domain that conforms to its schema (e.g. a specific movie). Every item has a **name** — a required, human-readable label (a movie's title, a job's role) that belongs to the item itself, not to the schema's fields. The rest of its data is its schema-defined attributes. A name is a label, not an identifier: two items may share one.
_Avoid_: record, row, movie, entry

**Rating**:
A standing reaction to one item — dislike, like, or love, in increasing affinity. One current rating per item; re-rating replaces it. A rating is a single reaction, not an ordered list.
_Avoid_: ranking, score, review, vote
