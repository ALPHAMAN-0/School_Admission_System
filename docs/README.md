# Documentation

Index of the project documentation. The documents live in the repository next to the code.

## What is here

| Folder or file | Holds |
|----------------|-------|
| [architecture/](architecture/README.md) | The architecture description in arc42 format: twelve sections, from goals to glossary. |
| [adr/](adr/README.md) | Architecture decision records. One file per decision, with the index and the template. |
| [requirements/traceability-matrix.md](requirements/traceability-matrix.md) | Each requirement linked to its design, its code, its tests and its status. |

The project-level notes stay where they are: [`README.md`](../README.md) (run and API),
[`ASSUMPTIONS.md`](../ASSUMPTIONS.md) (choices made where the scope was open) and
[`AI_USAGE.md`](../AI_USAGE.md) (how AI tools were used).

## Docs as code

- Docs live in this repository, next to the code they describe.
- Documents are Markdown. Diagrams are Mermaid, written in the Markdown, so they render on GitHub.
- A change that changes behaviour, structure or configuration updates the matching document in the same pull request as the code.
- A new architectural decision gets a new ADR. An accepted ADR is never rewritten. To change a decision, write a new ADR that supersedes it and update the old one's status line only.
- Every new requirement gets a row in the traceability matrix.
- Links between documents are relative, so they work on GitHub and in a local clone.
