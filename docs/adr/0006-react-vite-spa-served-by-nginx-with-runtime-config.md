# ADR-0006: Ship the frontend as a React and Vite single-page app served by nginx, with runtime configuration

**Date**: unknown
**Status**: accepted
**Deciders**: repository maintainers
**Backfilled**: yes, reconstructed from the code on 2026-12-05. The original decision date is unknown.

## Context

The UI is a set of simple pages: a class list, an application page with a countdown, a list of
one student's applications, and an admin form. It calls one JSON API. The same container image
must work against different backend URLs without a rebuild.

## Decision

The frontend is a React 19 and TypeScript app built with Vite. The build output is static files
served by nginx. At container start, `frontend/docker/40-runtime-config.sh` writes
`config.js` from `API_BASE_URL`, and nginx limits `connect-src` in the Content-Security-Policy to
that backend. Live data uses polling (3 s for classes and the application page, 5 s for
"my applications"), not WebSockets.

## Alternatives Considered

### Alternative 1: Server-side rendering with Next.js (inferred)
- **Pros**: Pages render on the server.
- **Cons**: Needs a Node server at run time.
- **Why not**: Not needed for these simple pages. Not discussed in the repository. (inferred)

### Alternative 2: WebSockets or server-sent events for live counts
- **Pros**: Updates arrive at once.
- **Cons**: More server code and connection handling.
- **Why not**: `ASSUMPTIONS.md` states that polling is simpler and enough.

### Alternative 3: Build-time backend URL only
- **Pros**: Simpler build.
- **Cons**: A new image is needed for each backend.
- **Why not**: Runtime configuration allows one image to serve any backend. `VITE_API_BASE_URL` still works at build time for local development.

## Consequences

### Positive
- The image is static files behind nginx, with strict security headers.
- Changing the backend URL needs only an environment variable.

### Negative
- Polling adds requests. The client skips a tick while a request is still in flight.

### Risks
- A wrong `API_BASE_URL` shows an empty page. The client checks the response shape and shows a plain message instead.
