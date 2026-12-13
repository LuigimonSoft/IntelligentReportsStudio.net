# Reference baseline

## Selection status

**Unselected.** The supplied design identifies `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a documentation discovery location. The reference index lists a local TypeScript candidate under `/Volumes/Samsung_T5/Carlos/Aprendizaje/Rust/IntelligentReportsStudio/runtime`, but the delivery does not retain its source contents or establish its authority. Index entries alone are not source evidence.

| Required evidence | Status |
|---|---|
| Authoritative source identifier and repository URL | Unknown; the indexed local directory is only a candidate. |
| Full immutable commit SHA | Unverified. A previous inspection reported `39a983d1c2f32de60a66dc6dc3f2a1c31831f597` for the local candidate, but the delivered evidence does not establish that indexed files belong to it or that it is authoritative. |
| Retrieval date | Unknown. |
| License | Unknown for the candidate and its dependencies. |
| Prerequisites | Unknown until the authoritative manifest and environment requirements are retained. |
| Fixture command | Unverified; retain the authoritative manifest, prerequisites and reproducible invocation and results. |

## Report-to-PDF path and dependencies

**Blocked by missing source evidence.** Earlier inspections named `doc:2:bridge.ts`, `doc:2:core.ts`, `doc:2:engine/layout.ts` and `doc:2:adapters/pdf.ts` as possible entry, layout and PDF adapter locations. Those names are investigation leads, not a verified execution path. In particular, the `core.ts` excerpt and the adapter and package-manifest inspections were not retained in the delivery. The native save implementation is also unidentified.

To establish the path, retain accessible source excerpts or commit-pinned links for the entry point, all calls through layout compilation and PDF generation, the adapter and the native save boundary. Trace imports and dynamic imports transitively and retain the relevant manifest and lockfile evidence for layout, fonts, images, charts and other dependencies. Identify bundled artifact provenance and licenses and verify environment requirements. Until then, neither the complete execution path nor its dependency closure is established.

## Discrepancies and next evidence

The design described TypeScript source as unavailable at design time; the later index lists a local candidate, but does not establish its authority or provide reviewable contents. No behavioral comparison against authoritative documentation has been substantiated, so behavioral discrepancies remain unknown. Confirm ownership, retain immutable source and documentation evidence, and execute reproducible fixtures before selecting a baseline or claiming parity. See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md).
