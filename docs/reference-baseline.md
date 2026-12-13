# Reference baseline

## Selection status

**Unselected.** The supplied design identifies `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a documentation discovery location. The reference index lists a local TypeScript candidate under `/Volumes/Samsung_T5/Carlos/Aprendizaje/Rust/IntelligentReportsStudio/runtime`, and candidate source excerpts are described below, but its authority and association with a commit are not established. Index entries alone are not source evidence.

| Required evidence | Status |
|---|---|
| Authoritative source identifier and repository URL | Unknown; the indexed local directory is only a candidate. |
| Full immutable commit SHA | Unverified. A previous inspection reported `39a983d1c2f32de60a66dc6dc3f2a1c31831f597` for the local candidate, but the delivered evidence does not establish that indexed files belong to it or that it is authoritative. |
| Retrieval date | Unknown. |
| License | Unknown for the candidate and its dependencies. |
| Prerequisites | Unknown until the authoritative manifest and environment requirements are retained. |
| Fixture command | Unverified; retain the authoritative manifest, prerequisites and reproducible invocation and results. |

## Report-to-PDF path and dependencies

**Candidate static path; authoritative path and dependency closure unverified.** The indexed, unpinned `doc:2:bridge.ts` handles `export-pdf` by using a supplied layout or calling `layoutOf(request.project, pdfMeasureText, args)`, then `pdfForLayout`, then native `save_pdf` with the bytes and suggested title. Preview calls `layoutOf` and renders PDF bytes using dynamically imported `pdfjs-dist` and `/vendor/pdf.worker.min.mjs`. `doc:2:core.ts` calls `displayedProject` and `compileReport` with the report, datasets, text measurer, parameters and section heights; its `native` wrapper invokes Tauri. The native save implementation remains unidentified.

The accessible unpinned excerpts [core.ts](doc:2:core.ts) and [engine/layout.ts, bytes 0–4095](doc:2:engine/layout.ts@0:4096) show the `layoutOf` call into `compileReport` and its validation, imports and approximate measurement fallback. These indexed references retain candidate evidence, not an immutable revision or proof that the excerpts belong together. The layout excerpt imports charts, table and section appearance, types, expressions and validation; their transitive dependencies and the remainder of layout compilation are unresolved. The candidate `doc:2:engine/index.ts` exports `layout.ts`; the bridge supplies PDF font metrics. `doc:2:adapters/pdf.ts` implements `pdfBytes` as `buildPdf(layout)` followed by `doc.save()`. It imports vendored `pdf-lib.esm.min.js` and `lineHeight` and font-family mapping from `@reportstudio/mini-reports`; standard Helvetica, Times and Courier variants provide font metrics and embedded fonts. It embeds PNG or JPEG sources and dynamically imports `charts/renderChart.ts` for chart PNGs. Its margin clipping is conditional on margins being present.

The chart renderer uses `charts/d3.ts`, which imports vendored `d3.min.js`, and serializes SVG through browser Image and canvas APIs to PNG. The candidate `doc:2:package.json` declares d3 7.9.0, pdf-lib 1.17.1, pdfjs-dist 6.4.299 and a local `file:engine` mini-reports dependency; `doc:2:engine/package.json` exports its `index.ts`. The runtime manifest declares `node --test tests/*.test.ts`, but prerequisites, execution and its suitability as an authoritative fixture command are unverified. These observations are static and unpinned; the manifest does not establish the versions or provenance of the vendored artifacts. Further transitive imports, native save, lockfile, licenses and the complete dependency closure remain unresolved.

To establish the path, retain accessible source excerpts or commit-pinned links for the entry point, all calls through layout compilation and PDF generation, the adapter and the native save boundary. Trace imports and dynamic imports transitively and retain the relevant manifest and lockfile evidence for layout, fonts, images, charts and other dependencies. Identify bundled artifact provenance and licenses and verify environment requirements. Until then, neither the complete execution path nor its dependency closure is established.

## Discrepancies and next evidence

The design described TypeScript source as unavailable at design time; the later index supplies reviewable candidate excerpts, but does not establish their authority or revision. No behavioral comparison against authoritative documentation has been substantiated, so behavioral discrepancies remain unknown. Confirm ownership, retain immutable source and documentation evidence, and execute reproducible fixtures before selecting a baseline or claiming parity. See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md).
