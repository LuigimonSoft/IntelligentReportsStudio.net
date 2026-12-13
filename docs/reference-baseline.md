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

**Candidate static evidence; authoritative path and dependency closure unverified.** In the unpinned candidate [bridge.ts:194–198](doc:2:bridge.ts@9700:700), the `export-pdf` handler chooses `args.layout ?? layoutOf(request.project, pdfMeasureText, args)`, awaits `pdfForLayout(layout)`, then calls `native("save_pdf", { bytes: Array.from(bytes), suggestedName: layout.title })`. The [bridge cache](doc:2:bridge.ts@0:1600) constructs its entry with `bytes: pdfBytes(layout)`. When layout is not supplied, [core.ts layoutOf](doc:2:core.ts@6200:1500) calls `displayedProject(project, args)` and `compileReport(p.report, p.datasets, ...)`, passing text measurement, parameters and section heights. These retained excerpts identify a static candidate route to the native save boundary, not an observed execution or an authoritative, commit-pinned path. The native save implementation is outside the supplied scope.

The unpinned [core excerpt](doc:2:core.ts@0:16384) shows `layoutOf` calling `displayedProject` and `compileReport` with report, datasets, text measurement, parameters and section heights; its `native` wrapper invokes Tauri. The [layout excerpt](doc:2:engine/layout.ts@0:4096) shows validation, imports and an approximate measurement fallback. It imports charts, table and section appearance, types, expressions and validation; their transitive dependencies and the remainder of layout compilation are unresolved. These references are not commit-pinned or proof that the excerpts belong together.

The [candidate PDF adapter](doc:2:adapters/pdf.ts@0:10000) connects that cache to serialization with `bytes = buildPdf(layout).then((doc) => doc.save())`. Its imports name vendored `../vendor/pdf-lib.esm.min.js` and `lineHeight` and `reportPdfFontFamily` from `@reportstudio/mini-reports`. Its font metrics use standard Helvetica, Times and Courier variants; image sources beginning `data:image/png` use `embedPng`, and other sources use `embedJpg`, with a decode error on failure. Chart elements dynamically import `../charts/renderChart.ts`, call `chartPng` and embed the returned PNG. Clipping to report margins occurs only when margins exist. The [layout compiler](doc:2:engine/layout.ts@0:4096) imports charts, table and section appearance, types, expressions and validation; it validates inputs and falls back to `approximateMeasure` when no measurer is supplied. The [chart renderer imports](doc:2:charts/renderChart.ts@0:600) include chart colors and D3 functions; [charts/d3.ts](doc:2:charts/d3.ts@0:4096) loads `../vendor/d3.min.js` and exposes functions from `globalThis.d3`. In [renderChart.ts](doc:2:charts/renderChart.ts@10000:1253), `chartPng` serializes an SVG, loads it as an `Image`, draws to a canvas and returns `canvas.toDataURL('image/png')`. These excerpts retain candidate dependency links; bundled artifact provenance and transitive closure remain unverified.

The candidate `doc:2:package.json` declares d3 7.9.0, pdf-lib 1.17.1, pdfjs-dist 6.4.299 and a local `file:engine` mini-reports dependency; `doc:2:engine/package.json` exports its `index.ts`. The runtime manifest declares `node --test tests/*.test.ts`, but prerequisites, execution and its suitability as an authoritative fixture command are unverified. These observations are static and unpinned; the manifest does not establish versions or provenance of vendored artifacts. Further transitive imports, native save, lockfile, licenses and the complete dependency closure remain unresolved.

To establish the path, retain accessible source excerpts or commit-pinned links for the entry point, all calls through layout compilation and PDF generation, the adapter and the native save boundary. Trace imports and dynamic imports transitively and retain the relevant manifest and lockfile evidence for layout, fonts, images, charts and other dependencies. Identify bundled artifact provenance and licenses and verify environment requirements. Until then, neither the complete execution path nor its dependency closure is established.

## Discrepancies and next evidence

The design described TypeScript source as unavailable at design time; the later index supplies reviewable candidate excerpts, but does not establish their authority or revision. No behavioral comparison against authoritative documentation has been substantiated, so behavioral discrepancies remain unknown. Confirm ownership, retain immutable source and documentation evidence, and execute reproducible fixtures before selecting a baseline or claiming parity. See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md).
