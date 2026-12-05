# ADR-0001: Record architecture decisions

**Date**: 2026-12-05
**Status**: accepted
**Deciders**: repository maintainers
**Backfilled**: yes, reconstructed from the code on 2026-12-05. The original decision date is unknown; the date above is the date these records were written.

## Context

The repository already holds several choices that shape the system: the database locking rules,
the expiry model, the student identity model and the stack. Only some of them are written down,
and the main design notes sit in one file, `ASSUMPTIONS.md`, which lists choices without status
or history. A reader cannot tell which choices are still in force or why a choice was made.

## Decision

We record each significant architecture decision as an ADR in `docs/adr/`, using the Nygard
format from adr.github.io. Files are numbered in order and never renumbered. An accepted ADR is
not rewritten; a new ADR supersedes it.

## Alternatives Considered

### Alternative 1: Keep decisions only in ASSUMPTIONS.md
- **Pros**: One file, already in the repository.
- **Cons**: No status, no date, no link from code to decision. Entries are edited in place, so the history is lost.
- **Why not**: The file is still useful for open choices, but it cannot show which decisions were replaced. (inferred)

### Alternative 2: Keep decisions in a wiki or issue tracker
- **Pros**: Easy to edit and discuss.
- **Cons**: Lives outside the repository, so it does not change in the same pull request as the code.
- **Why not**: The repository is the single source of truth for the code, so its decisions should live beside it. (inferred)

## Consequences

### Positive
- Decisions are reviewed in the same pull request as the code they describe.
- Each decision has a number that code, docs and the traceability matrix can link to.

### Negative
- Every significant change needs a short extra document.

### Risks
- ADRs may be skipped for small changes that later turn out to matter. Reviewers should ask for one when a rule or a data store changes.
