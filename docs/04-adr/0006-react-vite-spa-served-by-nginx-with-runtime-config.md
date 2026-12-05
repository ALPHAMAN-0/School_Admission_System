---
status: accepted
date: 2026-11-18
decision-makers: project maintainers
---

# Ship the frontend as a React and Vite single-page app served by nginx, with runtime configuration

## Context and Problem Statement

The UI is a set of simple pages: a class list, an application page with a countdown, a list of
one student's applications, and an admin form. It calls one JSON API. The same container image
must work against different backend URLs without a rebuild. How should the frontend be built and
served, and how should it learn the backend URL?

## Decision Drivers

* The pages are simple and need no server-side rendering.
* One image must serve any backend URL.
* Live data must update without a page reload.

## Considered Options

* React 19 and Vite single-page app, static files behind nginx, backend URL written at container start (chosen)
* Server-side rendering with Next.js
* WebSockets or server-sent events for live counts
* Build-time backend URL only

## Decision Outcome

Chosen option: "React and Vite single-page app behind nginx, with runtime configuration", because the
pages need no server, one image can serve any backend, and polling is enough for live data.

The frontend is a React 19 and TypeScript app built with Vite. The build output is static files
served by nginx. At container start, `frontend/docker/40-runtime-config.sh` writes
`config.js` from `API_BASE_URL`, and nginx limits `connect-src` in the Content-Security-Policy to
that backend. Live data uses polling (3 s for classes and the application page, 5 s for
"my applications"), not WebSockets.

### Consequences

* Good, because the image is static files behind nginx, with strict security headers.
* Good, because changing the backend URL needs only an environment variable.
* Bad, because polling adds requests. The client skips a tick while a request is still in flight.
* Bad, because a wrong `API_BASE_URL` shows an empty page. The client checks the response shape and
  shows a plain message instead.

### Confirmation

`frontend/src/api/client.test.ts` and `frontend/src/pages/ClassListPage.test.tsx` cover the wrong-shape
and slow-server cases. The runtime config script is `frontend/docker/40-runtime-config.sh`, and the
CSP is in `frontend/nginx.conf`. A reviewer checks that a new page does not add a build-time URL.

## Pros and Cons of the Options

### React and Vite single-page app behind nginx (chosen)

* Good, because the result is static files and one image serves any backend.
* Bad, because every page loads its data from the browser.

### Server-side rendering with Next.js (inferred)

* Good, because pages render on the server.
* Bad, because it needs a Node server at run time.
* Not needed for these simple pages, and not discussed in the repository. (inferred)

### WebSockets or server-sent events for live counts

* Good, because updates arrive at once.
* Bad, because it means more server code and connection handling.
* `ASSUMPTIONS.md` states that polling is simpler and enough.

### Build-time backend URL only

* Good, because the build is simpler.
* Bad, because a new image is needed for each backend.
* `VITE_API_BASE_URL` still works at build time for local development.

## More Information

Backfilled on 2026-12-05 from the code and converted to MADR on 2026-12-06. Evidence:
`frontend/docker/40-runtime-config.sh`, `frontend/nginx.conf`, `frontend/Dockerfile`,
`frontend/src/config.ts`, `frontend/src/hooks/usePolledQuery.ts`, `ASSUMPTIONS.md`. The date is the
earliest git evidence: the runtime config script and nginx file were first added on 2026-11-18. The
original reasoning was not recorded; points marked (inferred) are reconstructed. Hosting on Vercel
serves the same build with a same-origin `/api` path: see [ADR-0007](0007-host-on-vercel-services-with-same-origin-api.md).
