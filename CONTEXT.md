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
