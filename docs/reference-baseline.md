# Reference baseline

**Selected reference** · [IntelligentReportsStudio master](https://github.com/LuigimonSoft/IntelligentReportsStudio/commit/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc) · `c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc`

## Report-to-PDF call chain and dependencies

The bridge calls pdfForLayout, which calls pdfBytes. The adapter invokes `buildPdf(layout)` followed by `doc.save()`.

The product owner confirmed ownership and selected IntelligentReportsStudio master as authoritative on 2026-12-14 (Toronto). GitHub resolved master to c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc on that date. The repository https://github.com/LuigimonSoft/IntelligentReportsStudio has an MIT LICENSE. The runtime tree 85f1265a0fd5fc91f472ac0823b829c96a9da109 is identical to the originally inspected branch. This selection replaces the preliminary inventory.

Prerequisites and fixture execution. Using Node 26.3.1 on macOS with the local engine link, 19/19 tests passed on an isolated export of the pinned revision. From runtime, run `node --permission --allow-fs-read=.. --test --test-isolation=none tests/engine.test.ts tests/footer-whitespace.test.ts tests/model-records.test.ts tests/rectangle-shapes.test.ts tests/font-families.test.ts`. A separate pdfBytes smoke test produced a two-page layout and 1,908 bytes starting with %PDF-. No .NET parity or native save-dialog claim.

Pinned runtime sources and lines include engine/types.ts 203–215, engine/validation.ts 23–25,356–362,486–490 (project and report v1, absent schemaVersion normalizes to 1, v2 rejected), core.ts 76–87 (rows omitted unless saveData is true). Export runs bridge.ts 194–198 → core.ts 185–217 → engine/layout.ts 75–87 → bridge.ts 25–31 → adapters/pdf.ts 56–210, then native save_pdf. PDF measurement uses engine/fonts.ts 79–85. The adapter embeds PNG/JPEG and rasterizes D3 charts via charts/renderChart.ts. The following inventory links the source, fixtures, defaults and remaining limits at this revision.

The 13 previously inventoried source paths match the pinned runtime tree. The legacy invoice fixture omits schemaVersion. Tests exercised arithmetic, field substitution, joins and null keys, pagination with 90 rows, empty datasets, legacy shapes, whitespace and font metrics. Native saving and browser chart rasterization were not exercised. The earlier unavailable-source observation is superseded by this evidence, not by a .NET compatibility claim.

## Evidence links

[Official commit](https://github.com/LuigimonSoft/IntelligentReportsStudio/commit/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc) · [MIT license](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/LICENSE) · [Runtime tree](https://github.com/LuigimonSoft/IntelligentReportsStudio/tree/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime)

See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md). Project ownership is the owner's statement. The repository license is recorded independently of third-party dependency licenses. The retrieval date in UTC was 2026-12-15.

| Source at the selected revision | Evidence |
|---|---|
| [package.json L1–16](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/package.json#L1-L16) | Private runtime package, local engine, pdf-lib 1.17.1 and D3 7.9.0. pdfjs-dist is distinct from PDF generation. |
| [bridge.ts L194–201](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/bridge.ts#L194-L201) | export-pdf uses supplied layout or computes one, obtains PDF bytes and requests native save. |
| [core.ts L185–217](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/core.ts#L185-L217) | Preview settings, relation queries, parameter validation, section heights and layout compilation. |
| [tabs/preview/previewSettings.ts L3–17](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tabs/preview/previewSettings.ts#L3-L17) | Filter on supplied parameter values or defaults. |
| [core.ts L112–127](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/core.ts#L112-L127) | Data query path for related tables. |
| [engine/layout.ts L1–25](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/layout.ts#L1-L25) | Chart points, table and section appearance, text expressions, line height and wrapping. |
| [engine/layout.ts L75–91](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/layout.ts#L75-L91) | Validate inputs, select the time and measured or approximate text width. |
| [engine/layout.ts L258–276](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/layout.ts#L258-L276) | Page creation. |
| [engine/layout.ts L414–427](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/layout.ts#L414-L427) | Render placements into layout elements. |
| [engine/expressions.ts L404–420](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/expressions.ts#L404-L420) | Expression evaluation and field substitution. |
| [engine/tableAppearance.ts L1–7](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/tableAppearance.ts#L1-L7) | Conditional backgrounds. |
| [engine/sectionAppearance.ts L1–10](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/sectionAppearance.ts#L1-L10) | Section rules. |
| [bridge.ts L25–31](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/bridge.ts#L25-L31) | JSON-keyed layout cache delegates to pdfBytes. |
| [adapters/pdf.ts L1–65](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/adapters/pdf.ts#L1-L65) | Vendored pdf-lib, standard fonts, metrics and document initialization. |
| [engine/fonts.ts L79–85](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/fonts.ts#L79-L85) | PDF family mapping. |
| [adapters/pdf.ts L89–119](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/adapters/pdf.ts#L89-L119) | Line measurement, baseline and underline. |
| [adapters/pdf.ts L170–196](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/adapters/pdf.ts#L170-L196) | Charts become PNG. Images are embedded as PNG or JPEG, cached, fitted proportionally and centered. Invalid resources raise a decoding error. |
| [engine/charts.ts L27–33](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/charts.ts#L27-L33) | Chart data points. |
| [charts/renderChart.ts L303–326](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/charts/renderChart.ts#L303-L326) | Chart rasterization. |
| [charts/d3.ts L1–2](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/charts/d3.ts#L1-L2) | Vendored D3. |
| [adapters/pdf.ts L203–210](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/adapters/pdf.ts#L203-L210) | Layout cache and asynchronous PDF serialization. |
| [engine/types.ts L203–215](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/types.ts#L203-L215) | Project JSON shape. |
| [engine/validation.ts L23–30](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/validation.ts#L23-L30) | Report version and validation. |
| [engine/validation.ts L356–371](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/validation.ts#L356-L371) | Project and schema version, dataset binding and group restrictions. |
| [engine/validation.ts L486–497](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/validation.ts#L486-L497) | Normalized schema output. |
| [core.ts L76–87](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/core.ts#L76-L87) | Template persistence and caller data handling. |
| [tests/fixtures/legacyProject.ts L8–18](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/fixtures/legacyProject.ts#L8-L18) | Invoice fixture. |
| [tests/fixtures/footerWhitespace.ts L1–22](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/fixtures/footerWhitespace.ts#L1-L22) | Whitespace fixture. |
| [tests/engine.test.ts L8–28](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/engine.test.ts#L8-L28) | Arithmetic, dates and field templates. |
| [tests/engine.test.ts L38–89](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/engine.test.ts#L38-L89) | Groups, pagination, overflow, empty data and validation failures. |
| [tests/footer-whitespace.test.ts L7–24](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/footer-whitespace.test.ts#L7-L24) | Growing rows and anchored footer. |
| [tests/model-records.test.ts L7–23](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/model-records.test.ts#L7-L23) | Joins, sorting and filters. |
| [tests/rectangle-shapes.test.ts L8–21](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/rectangle-shapes.test.ts#L8-L21) | Legacy shapes and default styles. |
| [tests/font-families.test.ts L7–23](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/font-families.test.ts#L7-L23) | JSON round trip and PDF fonts, layout, serialization and widths. |
| [Native save L312–327](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/src-tauri/src/commands/mod.rs#L312-L327) | Checks PDF header and 100 MiB bound, then prompts for a file. |

## Execution and limits

Run in a clean export of the selected commit, with Node 26.3.1 and its TypeScript support. The first run without the local engine link could not resolve the package. The successful run used the following setup from the export root with no external downloads.

```sh
cd runtime
mkdir -p node_modules/@reportstudio
ln -s ../../engine node_modules/@reportstudio/mini-reports
node --permission --allow-fs-read=.. --test --test-isolation=none tests/engine.test.ts tests/footer-whitespace.test.ts tests/model-records.test.ts tests/rectangle-shapes.test.ts tests/font-families.test.ts
```

The 19 selected tests passed with zero failures or skips. This subset does not exercise the full native UI or chart rasterization. The design's earlier lack of source has been resolved by the owner and this revision. The observed v1 default and invalid-version rejection agree with the inspected implementation. Other discrepancies remain unassessed.

## Additional smoke test

Save the following as pdf-smoke.mjs at the export root and run `node --permission --allow-fs-read=.. ../pdf-smoke.mjs` from runtime.

```js
import {whitespaceProject} from './runtime/tests/fixtures/footerWhitespace.ts';
import {compileReport,validateProject} from './runtime/engine/index.ts';
import {pdfMeasureText,pdfBytes} from './runtime/adapters/pdf.ts';
import assert from 'node:assert/strict';
const p=whitespaceProject();
delete p.schemaVersion;
assert.equal(validateProject(p).schemaVersion,1);
assert.throws(()=>validateProject({...p,schemaVersion:2}),/Unsupported report schema version/);
const layout=compileReport(p.report,p.datasets,{measureText:pdfMeasureText});
const bytes=await pdfBytes(layout);
assert.equal(Buffer.from(bytes.subarray(0,5)).toString(),'%PDF-');
console.log(layout.pages.length,bytes.length,'bytes, %PDF-');

```

The smoke test validated legacy schema normalization, rejection of version 2 and the PDF header. Byte size records this run only. The .NET feature statuses remain unchanged.

## Selected test results

The lines below reproduce the test names. In the rectangle test, “table cell” refers to a grouped box whose ID is `table-cell`. It checks object identity after conversion, without exercising `.table` or `.cell` metadata. The font test checks nonempty PDF bytes. Only the separate smoke test above checks the PDF header.

- ✔ original invoice calculations, arithmetic precedence and decimal total
- ✔ formulas cannot execute JavaScript or access object prototypes
- ✔ field templates, newline literals, formatting and page tokens
- ✔ builder preserves original section order and grouping API
- ✔ sample renders fields, category groups, final total and page numbering
- ✔ pagination repeats group header and page footer, keeps all rows and prints total once
- ✔ group aggregates use group rows, report total uses all invoice rows
- ✔ long descriptions wrap and increase row height without losing content
- ✔ empty datasets produce a valid invoice with zero total; oversized rows report an error
- ✔ validation rejects invalid schema, nonfinite values, remote images and duplicate IDs
- ✔ section layout preserves blank detail space and anchors report/page footers with empty data
- ✔ resized detail is a data area rather than a giant repeated row; enlarged page footer matches designer
- ✔ section layout paginates overflow without losing rows or duplicating final totals
- ✔ portable font families survive JSON and use their own PDF metrics and fonts
- ✔ growing rows consume blank footer space without shifting bottom content or editing the JSON
- ✔ model query follows chained joins, exposes empty schemas and applies filters and sorting
- ✔ saved parent is the default root of a model query
- ✔ rectangles share the vector shape model, border and fill defaults
- ✔ old standalone rectangles upgrade while table cell boxes remain unchanged
