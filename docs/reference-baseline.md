# Reference baseline

## Selection status

**Unselected.** The supplied TypeScript directory is a useful local candidate, but its authority has not been established. The local Git evidence identifies commit `39a983d1c2f32de60a66dc6dc3f2a1c31831f597` and reports no non-ignored changes. It explicitly does not establish source authority, remote availability, or the state of ignored files. Consequently, the observations below describe the supplied local files; they are not an approved compatibility target or proof that every supplied file matches that commit.

| Evidence | Status |
|---|---|
| Authoritative source identifier | Unknown. The supplied local candidate is `/Volumes/Samsung_T5/Carlos/Aprendizaje/Rust/IntelligentReportsStudio/runtime`; its authority and repository URL need confirmation. |
| Full commit | Local Git reports `39a983d1c2f32de60a66dc6dc3f2a1c31831f597`; its suitability as the baseline is unverified. |
| Retrieval date | Unknown; the evidence does not record when the candidate was retrieved. |
| License | Unknown; license evidence for the candidate and bundled dependencies is needed. |
| Prerequisites | `package.json` describes a Node-based build and test setup with TypeScript and esbuild, but a supported Node version and complete environment are unverified. |
| Fixture command | `package.json` defines `node --test tests/*.test.ts` as its test script. Whether it runs successfully in the required environment, and which command produces approved comparison fixtures, is unverified. No execution is claimed. |

## Discovery and scope

The approved design identifies `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a discovery location. The supplied reference index also exposes the separate local TypeScript candidate as `doc:2:` references. The indexed paths include `bridge.ts`, `core.ts`, `engine/layout.ts`, `engine/validation.ts`, `adapters/pdf.ts`, and tests and fixtures. The index establishes indexed references, not a complete filesystem search or source authority. The supplied local Git status is scoped as described above; it is not fixture execution or QA evidence. Earlier claims that searches returned no TypeScript references are superseded by this available index and are not substantiated here.

## Local report-to-PDF path

The following source references are local candidate paths, associated with the reported local commit only as qualified above. No authoritative commit-pinned URL is available.

1. `bridge.ts`, `call`, handles `preview` by calling `layoutOf(project, pdfMeasureText, args)`. `export-pdf` uses a supplied layout or calls the same function, obtains `pdfForLayout` bytes, and invokes the Tauri `save_pdf` command. `render-preview` uses those PDF bytes with PDF.js. Preview and export cache bytes by serialized layout.
2. `core.ts`, `layoutOf`, validates supplied parameter values, calls `displayedProject`, then calls `compileReport` with the report, datasets, PDF text measurer, parameter values and section heights. `displayedProject` uses preview settings and, when relations exist, queries related records. It attaches field and resource diagnostics to the layout.
3. `engine/layout.ts`, `compileReport`, validates the project and builds a paginated `ReportLayout`. Its imports identify `charts.ts`, `tableAppearance.ts`, `sectionAppearance.ts`, `types.ts`, `expressions.ts`, and `validation.ts` as direct layout dependencies. Text wrapping uses the injected measurement function; absent one, it uses `approximateMeasure`. The inspected portion handles sections, grouping, empty messages, page breaks and pagination. The remainder and transitive modules require further review.
4. `adapters/pdf.ts`, `pdfBytes` and `buildPdf`, turn the layout into PDF bytes using the bundled `vendor/pdf-lib.esm.min.js`. It uses `reportPdfFontFamily` and `lineHeight` from `@reportstudio/mini-reports`, maps text to standard Helvetica, Times or Courier variants, and measures with standard-font metrics. It draws text, shapes, lines and boxes, clips to margins when present, embeds PNG/JPEG images and dynamically imports `charts/renderChart.ts` for chart PNGs. Images are cached by source; a decoding failure raises an error identifying the band and element.
5. `package.json` declares `pdf-lib` 1.17.1, `d3` 7.9.0, `pdfjs-dist` 6.4.299 and the local `engine` package. The adapter imports a bundled PDF library, so correspondence of that artifact to the declared package and its license remains unverified. Chart rendering, font-family mapping, image decoding constraints, other transitive dependencies and native save behavior need further inspection.

This is a source inspection, not an executed trace. `bridge.ts`, `core.ts`, `engine/layout.ts`, and `adapters/pdf.ts` are available in the supplied `doc:2:` index; source links pinned to an authoritative revision remain unavailable.

## Documentation discrepancies and open work

The previously recorded inventory said the adapter and execution path were unknown; the newly supplied local files now locate the path above. The earlier approved design described the source as unavailable at design time; that statement does not establish the current candidate's authority. No runtime comparison with reference documentation has been performed, so behavioral discrepancies remain unknown.

Confirm ownership and authoritative repository, verify the complete commit and working tree including relevant ignored artifacts, capture retrieval date and licenses, inspect remaining dependencies, and run and retain reproducible fixture results before selecting a baseline. See [JSON compatibility](json-compatibility.md) and [feature matrix](feature-matrix.md).
