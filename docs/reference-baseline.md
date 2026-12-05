# Reference baseline

## Selection status

**Unselected.** The supplied TypeScript directory is a local candidate, but its authority has not been established. Local Git evidence identifies commit `39a983d1c2f32de60a66dc6dc3f2a1c31831f597` and reports no non-ignored changes. It does not establish source authority, remote availability, or the state of ignored files. The observations below describe supplied local source, not an approved compatibility target or proof that every supplied file matches that commit.

| Evidence | Status |
|---|---|
| Authoritative source identifier | Unknown. The supplied local candidate is `/Volumes/Samsung_T5/Carlos/Aprendizaje/Rust/IntelligentReportsStudio/runtime`; its authority and repository URL need confirmation. |
| Full commit | Local Git reports `39a983d1c2f32de60a66dc6dc3f2a1c31831f597`; its suitability as the baseline is unverified. |
| Retrieval date | Unknown; the evidence does not record when the candidate was retrieved. |
| License | Unknown; license evidence for the candidate and bundled dependencies is needed. |
| Prerequisites | `package.json` describes a Node-based build and test setup with TypeScript and esbuild. A supported Node version and complete environment are unverified. Chart rasterization additionally uses browser DOM, SVG, Image and canvas APIs as described below. |
| Fixture command | `package.json` defines `node --test tests/*.test.ts` as its test script. Whether it succeeds in the required environment, and which command produces approved comparison fixtures, is unverified. No execution is claimed. |

## Discovery and scope

The approved design identifies `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a discovery location. The supplied reference index also exposes the separate local TypeScript candidate as `doc:2:` references. The indexed paths include `bridge.ts`, `core.ts`, `engine/layout.ts`, `engine/validation.ts`, `adapters/pdf.ts`, chart modules, tests and fixtures. The index establishes indexed references, not a complete filesystem search or source authority. The supplied local Git status has the scope described above; it is not fixture execution or QA evidence. Earlier claims that searches returned no TypeScript references are superseded by the available index and are not substantiated here.

## Local report-to-PDF path

The following source references are local candidate paths, associated with the reported local commit only as qualified above. No authoritative commit-pinned URL is available.

1. `doc:2:bridge.ts`, `call`, handles `preview` by calling `layoutOf(project, pdfMeasureText, args)`. `export-pdf` uses a supplied layout or calls the same function, obtains `pdfForLayout` bytes, and invokes the Tauri `save_pdf` command. `render-preview` uses those PDF bytes with PDF.js. Preview and export cache bytes by serialized layout.
2. `doc:2:core.ts`, `layoutOf`, validates supplied parameter values, calls `displayedProject`, then calls `compileReport` with the report, datasets, PDF text measurer, parameter values and section heights. `displayedProject` uses preview settings and, when relations exist, queries related records. It attaches field and resource diagnostics to the layout.
3. `doc:2:engine/layout.ts`, `compileReport`, validates the project and builds a paginated `ReportLayout`. Its imports identify `charts.ts`, `tableAppearance.ts`, `sectionAppearance.ts`, `types.ts`, `expressions.ts`, and `validation.ts` as direct layout dependencies. Text wrapping uses the injected measurement function; absent one, it uses `approximateMeasure`. The inspected portion handles sections, grouping, empty messages, page breaks and pagination. Complete behavior and the transitive dependency closure of these modules remain unassessed.
4. `doc:2:adapters/pdf.ts`, `pdfBytes` and `buildPdf`, turn the layout into PDF bytes using `vendor/pdf-lib.esm.min.js`. The adapter uses `reportPdfFontFamily` and `lineHeight` from `@reportstudio/mini-reports`, draws text, shapes, lines and boxes, clips to margins when present, embeds images, and dynamically imports `charts/renderChart.ts` for chart PNGs. `pdfBytes` caches a promise by layout object; the bridge has a separate serialized-layout cache.
5. `doc:2:package.json` declares `pdf-lib` 1.17.1, `d3` 7.9.0, `pdfjs-dist` 6.4.299 and the local `engine` package. The PDF adapter imports a bundled artifact, so correspondence to the declared package and its license remain unverified. Native save behavior and the full transitive dependency closure remain unassessed.

## Inspected rendering dependencies

These are static observations, not executed traces or compatibility claims. The `doc:2:` references identify supplied source; neither the local Git report nor the index establishes commit-pinned content for these files.

- **Fonts and measurements:** `doc:2:engine/fonts.ts` maps `serif` and `monospace` directly; Georgia, Palatino and Garamond map to serif, Consolas to monospace, and remaining or unknown families fall back to sans-serif. CSS uses named system-font stacks, whereas `doc:2:adapters/pdf.ts` maps the three PDF families to standard Times, Courier and Helvetica variants, selecting bold and italic variants from the style. The adapter measures text with standard-font metrics and converts widths from points to inches; drawing uses font metrics and `lineHeight`. Font availability, character coverage and visual parity have not been tested.
- **Images:** `doc:2:adapters/pdf.ts` calls `embedPng` for sources starting with `data:image/png` and `embedJpg` for other nonempty sources that reach the image branch. It caches embedded images by source and centers them with aspect-preserving fit. Decoder failures are replaced with an error naming the band and element. `doc:2:engine/validation.ts`, as inventoried in [JSON compatibility](json-compatibility.md), permits an empty source or embedded base64 PNG/JPEG data. Validation of the source string does not prove image bytes can be decoded; supported image variants and decoder behavior remain untested.
- **Charts:** `doc:2:adapters/pdf.ts` calls `chartPng` with chart data or an empty array and dimensions twice the PDF element dimensions in points, then embeds the result as PNG. `doc:2:charts/renderChart.ts` imports `chartCategoryColor` from `charts/chartColors.ts` and D3 operations from `charts/d3.ts`; it produces SVG and converts it via `XMLSerializer`, `Blob`, object URL, `Image` and a canvas to a PNG data URL. The canvas dimensions are rounded up and bounded to at least one pixel, and the object URL is revoked in `finally`. Loading failure reports `Could not render chart.` The renderer filters nonpositive values from pie and donut charts and renders an empty-data message when appropriate. Its browser APIs, D3 implementation and category-color behavior require an available compatible environment and further verification; their presence in the index alone does not prove runtime availability.
- **Other layout dependencies:** The direct imports listed above identify where chart data preparation, table and section appearance, expressions, model types and validation participate in layout. The source evidence inspected so far does not establish all their transitive imports or runtime effects. The bundled PDF and D3 artifacts are indexed, but their exact provenance, licenses and artifact-to-package correspondence are not established. The implementation and environment requirements of Tauri's native save command have not been inspected.

## Documentation discrepancies and open work

The previously recorded inventory said the adapter and execution path were unknown; the supplied local files locate the path above. The earlier approved design described the source as unavailable at design time; that statement does not establish the current candidate's authority. No runtime comparison with reference documentation has been performed, so behavioral discrepancies remain unknown.

Confirm ownership and authoritative repository, verify the complete commit and working tree including relevant ignored artifacts, capture retrieval date and licenses, inspect the remaining dependency closure and native save implementation, and run and retain reproducible fixture results before selecting a baseline. See [JSON compatibility](json-compatibility.md) and [feature matrix](feature-matrix.md).
