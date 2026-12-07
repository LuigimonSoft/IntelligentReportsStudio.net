# Reference baseline

## Selection status

**Unselected.** The supplied TypeScript directory is a local candidate, not an established authoritative source. Local Git reports commit `39a983d1c2f32de60a66dc6dc3f2a1c31831f597` and no non-ignored changes. This does not establish authority, remote availability, the state of ignored files, or that every indexed file corresponds to that commit. No commit-pinned source URL is available.

| Evidence | Status |
|---|---|
| Source identifier | Local candidate: `/Volumes/Samsung_T5/Carlos/Aprendizaje/Rust/IntelligentReportsStudio/runtime`. Ownership, authoritative repository and URL are unknown. |
| Commit | Local Git reports the full SHA above; its suitability as a baseline and the association of individual indexed files are unverified. |
| Retrieval date | Unknown. |
| License | Unknown for the candidate and bundled dependencies. |
| Prerequisites | The candidate's `package.json` describes a Node-based TypeScript and esbuild setup. Supported Node version and complete environment are unverified. Chart rasterization uses browser APIs. |
| Fixture command | `package.json` declares `node --test tests/*.test.ts`; its successful execution and an approved comparison-fixture command are unverified. |

The approved design names `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a discovery location. The supplied index separately identifies candidate files as `doc:2:` references. It is an index, not proof of a complete filesystem search. The `save_pdf` index search returned no references; this does not prove the native implementation is absent.

## Report-to-PDF path

These are static observations of the supplied candidate. They are not execution evidence, and the references are not verified as commit-pinned content.

1. `doc:2:bridge.ts`, `call`: `preview` calls `layoutOf(project, pdfMeasureText, args)`. `export-pdf` uses an supplied layout or calls `layoutOf`, obtains bytes through `pdfForLayout`, and invokes native `save_pdf`. Preview uses PDF.js to render the bytes. The bridge caches by serialized layout.
2. `doc:2:core.ts`, `layoutOf` and `displayedProject`: the earlier source inspection identified parameter validation, preview settings, related-record querying, layout compilation and diagnostics. The currently available excerpt was compacted, so these observations require rechecking against retained source before treating them as independently substantiated.
3. `doc:2:engine/layout.ts`, `compileReport`, validates and paginates the report. It imports `charts.ts`, `tableAppearance.ts`, `sectionAppearance.ts`, `types.ts`, `expressions.ts`, and `validation.ts`. It handles wrapping, sections, grouping, page breaks and page counters. The injected measurement function determines wrapping; otherwise `approximateMeasure` is used.
4. `doc:2:adapters/pdf.ts`, according to the earlier adapter inspection, converts the layout to PDF using `vendor/pdf-lib.esm.min.js`, draws elements, embeds images and imports the chart renderer. The adapter inspection also identified clipping and separate layout-object caching. Its detailed source excerpt is not present in the current retained context; recheck it before relying on these details.
5. `doc:2:package.json`, according to the earlier inspection, declares `pdf-lib` 1.17.1, `d3` 7.9.0, `pdfjs-dist` 6.4.299 and the local engine package. The bundled artifacts' provenance, correspondence to those packages and licenses are unverified.

## Dependency investigation

- **Expressions and appearance:** `doc:2:engine/expressions.ts` tokenizes, parses and evaluates expressions, including field and parameter references, formulas, arithmetic and a bounded function set; `renderText` uses `Intl` for formatting. `sectionAppearance.ts` evaluates visibility and background expressions; visibility must be boolean and a computed background must be a six-digit hex color. `tableAppearance.ts` merges table, column, row and cell styles in that order, and evaluates cell background expressions. These modules import engine types and the expression evaluator; no external expression runtime is identified in these files.
- **Validation and types:** `engine/validation.ts` imports charts, fonts, expressions, SQL type validation and band traversal. `engine/sqlTypes.ts` maps SQL metadata to JSON transport types. `engine/types.ts` declares the layout and model types and constructor defaults. `engine/index.ts` re-exports engine modules. Source-level observations and limitations are recorded in [JSON compatibility](json-compatibility.md).
- **Charts:** `engine/charts.ts` groups current dataset rows, aggregates and sorts values, and limits results; missing bindings or unsuitable fields yield no points. `charts/d3.ts` loads `vendor/d3.min.js` and exposes D3 operations from `globalThis.d3`. Earlier inspection of `charts/renderChart.ts` identified `chartColors.ts`, SVG and browser serialization, Image and canvas APIs, and PNG conversion. The vendored D3 implementation, artifact provenance and browser availability remain unverified.
- **Fonts:** Earlier inspection of `engine/fonts.ts` and `adapters/pdf.ts` identified mappings to PDF standard Times, Courier and Helvetica families, with bold and italic variants, and PDF font metrics used for text measurement. The detailed excerpts are not retained here. Installed fonts, glyph coverage, metrics and visual parity remain untested.
- **Images:** `engine/validation.ts`, `validateReport`, accepts an empty `src` or embedded base64 PNG/JPEG source strings. Earlier adapter inspection identified `embedPng`/`embedJpg`, aspect-preserving fit and contextual decode errors. The bundled decoder implementation, valid image variants and actual decoding remain unverified; validation of the source string does not establish decodability.
- **Queries and parameters:** `tabs/preview/previewSettings.ts` clones the project, filters dataset rows using parameter values and can omit report header or footer. `tabs/data/records/modelQuery.ts` imports preview settings and records query helpers; it builds inner joins, excludes null join keys, uses strict equality and limits joined combinations to 100,000. `recordsQuery.ts` imports `relations.ts` and Spanish localization data; it applies filters, searching, sorting and limits. `engine/relations.ts` separately implements strict equality inner or left joins with null keys never matching. `shared/parameters/reportParameters.ts` defines value precedence, persistence and conversion for expression parameters. Whether every query path is reached during a particular export depends on the unretained `core.ts` excerpt.
- **Diagnostics and geometry:** `engine/fieldDiagnostics.ts` inspects visible expressions and fields without blocking an otherwise valid report. `engine/resourceDiagnostics.ts` inspects generated layout elements for missing image sources and font fallbacks. `tabs/design/report-area/sectionGeometry.ts` computes section heights using engine wrapping and line height. The native `save_pdf` implementation and its environment requirements remain unidentified.

The inspected source outlines the relevant dependency graph, but does not establish the full runtime closure, bundled-library internals, native save behavior or execution environment.

## Discrepancies and next evidence

The approved design recorded the TypeScript source as unavailable at design time; the present index exposes a local candidate, whose authority remains unknown. No runtime comparison with authoritative documentation has been performed, so behavioral discrepancies remain unknown. Confirm source ownership, immutable file provenance including ignored artifacts, retrieval date and licenses; inspect the native save implementation and bundled dependencies; and retain reproducible fixture results before selecting a baseline. See [feature matrix](feature-matrix.md).
