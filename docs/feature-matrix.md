# Feature matrix

The [reference baseline](reference-baseline.md) is **unselected**. The candidate source is not commit-pinned, and .NET compatibility has not been investigated. Portable excerpts for the relationship-query assertions, `templateOnly`, report identity and formula checks, and page and section validation are retained in [JSON compatibility](json-compatibility.md#additional-retained-candidate-evidence); the PDF call chain and adapter excerpts are retained in the [baseline](reference-baseline.md#retained-adapter-evidence). Table, chart, shape, line, box and fixture excerpts are retained below. Local `doc:2` links are discovery locators, not portable evidence: any detail relying solely on them, including image-type acceptance, remains an unverified investigation lead. JSON paths do not establish a complete schema. No reference or .NET comparison execution is evidenced.

| Feature and JSON path | Source and fixture evidence | Defaults and edge cases | .NET status | Tests and limitations |
|---|---|---|---|---|
| Report version: `$.report.version` | The retained `doc:2:engine/validation.ts` excerpt checks `report.version` against `1`. | Other report versions trigger an error in this candidate excerpt; authoritative supported versions are unknown. | Not investigated | No execution or comparison evidenced. |
| Project and schema versions: `$.version`, `$.schemaVersion` | The retained legacy factory returns `version: 1` and omits `schemaVersion`. | Acceptance, normalization and migration are unknown. | Not investigated | Static fixture input only; no validation result evidenced. |
| Datasets: `$.datasets[*].schema.fields`, `$.datasets[*].data` | The retained whitespace fixture constructs a `rows` dataset with a text `description` field and generated rows. | Its `count = 3` is a fixture argument default. Schema defaults, limits and null behavior are unknown. | Not investigated | Fixture execution and generated output not evidenced. |
| Sections, grouping and pagination: `$.report.details[*]`, headers and footers | The retained legacy excerpt binds address and invoice details and calls `groupBy('category')`; the whitespace excerpt binds a detail to rows. | Layout defaults, grouping rules and rendered page-break behavior are unknown; the candidate validation restriction is recorded below. | Not investigated | Fixture inputs do not establish rendered pages or test assertions. |
| Tables: `$.report.details[*].band.elements`, `.table`, `.cell` | The retained legacy excerpt calls `createTable(...)`; candidate validation excerpts are retained below. | Candidate checks require 1–20 integer rows, 1–12 integer columns and at most 80 cells; width, row heights and column widths have additional constraints below. Generated contents and layout remain unknown. | Not investigated | Unpinned static checks and fixture input only; no table output, execution or comparison evidenced. |
| Text, expressions and page counters: paths under report bands | The indexed fixture factories are investigation leads; the retained excerpts do not establish expression or rendering behavior. | Defaults and edge cases unknown. | Not investigated | No executed output or retained test assertions. |
| Relationships and model queries: `$.relations[*].from`, `$.relations[*].to`, `$.relations[*].cardinality`, `$.dataModel.rootDataset` | Candidate `doc:2:tests/model-records.test.ts` constructs two `1:n` relations and datasets with null join keys. | The test expects the saved root by default and an explicit table to override it; null-key behavior is not isolated. | Not investigated | Static assertions expect chained INNER JOINs, sorted and limited results, filtering, a filter group and columns for an empty root dataset. No execution or comparison evidenced. |
| Persistence and parameters: `$.schemaVersion`, `$.saveData`, `$.datasets[*].data`, `$.parameters[*]` | Unpinned [candidate core excerpt](doc:2:core.ts@0:16384): `templateOnly` constructs a project passed to `validateProject`; `layoutOf` validates parameter values. | `templateOnly` uses `project.schemaVersion ?? 1` and retains cloned records only for `saveData === true`; otherwise it supplies empty arrays. Parameter validation selects the first non-nullish value from `args.values[parameter.id]`, `parameter.value`, `parameter.defaultValue`, then `''`, and trims its string representation. Effects of validation and expression evaluation remain unknown. | Not investigated | Static source observation only; no retained execution, fixture assertion or comparison. |
| Report identity and formulas: `$.report.id`, `$.report.title`, `$.report.formulas` | Candidate `doc:2:engine/validation.ts` checks ID and title strings of at most 200 characters and an optional formulas array of at most 100 entries. | Empty ID and title pass these text checks; formula names and expressions have additional checks. | Not investigated | Static validator excerpt only; no execution or compatibility comparison. |
| Page and margins: `$.report.page.width`, `.height`, `.margins.{top,right,bottom,left}` | [Candidate validation excerpt](doc:2:engine/validation.ts@0:12000); no fixture retained for these limits. | Width 3–30, height 3–40, margins 0–10; remaining width and height each at least 0.5. Finite numbers required; units unverified. | Not investigated | Static checks only; no execution or comparison. |
| Detail and section limits: `$.report.details`, band `.sections`, `.elements`, `.height`, `.pageBreakBefore` | [Candidate validation excerpt](doc:2:engine/validation.ts@0:12000); legacy and whitespace fixture inputs bind details. | 1–20 details; at most 100 sections, eight nested levels and 200 elements per section; height 0.05–30. Nested `pageBreakBefore: true` is rejected; optional flag must be boolean. | Not investigated | Static checks and fixture inputs only; rendered pagination and execution unknown. |
| Lines: `$.report.pageFooter.elements[*].type`, `.x`, `.y`, `.width`, `.height`, `.style.color` (also other band elements) | The [candidate validator](doc:2:engine/validation.ts@5600:600) lists `line`; the [PDF adapter](doc:2:adapters/pdf.ts@5900:900) draws it with `drawLine`. The [footer fixture, line 20](doc:2:tests/fixtures/footerWhitespace.ts@1100:650), constructs `footer-line` at `y = pageFooter.height - .38`, width `7`, height `.01`. | The adapter draws horizontally from `x` to `x + width`, centered half a height below the top edge, with thickness equal to height and color from the layout element's style. Other defaults and edge cases are unknown. | Not investigated; compatibility unassessed | Unpinned static source and fixture input only; no fixture execution, PDF output or .NET comparison evidenced. |
| Boxes: `$.report.header.elements[*].type`, `.x`, `.y`, `.width`, `.height`, `.style.color`, `.borderWidth`, `.borderColor`, `.groupId` (also other band elements) | The [candidate validator](doc:2:engine/validation.ts@5600:600) lists `box`; the [PDF adapter](doc:2:adapters/pdf.ts@5900:900) calls `drawRectangle`. The [rectangle test, lines 13–21](doc:2:tests/rectangle-shapes.test.ts@700:750), constructs a standalone box at `(.3, .1)` with size `(2, .4)` and a box with `groupId: 'table'`. | The adapter uses style color as fill, defaults absent border width to `0`, supplies border color only when present, and insets the rectangle by half the border width on each side. The test asserts that `upgradeRectangles` converts the standalone box to a rectangle shape while leaving the table-cell box unchanged; no general migration rule is established. | Not investigated; compatibility unassessed | Static test assertions and unpinned adapter observations only; test execution, rendered output, boundary behavior and .NET comparison are not evidenced. |
| Shapes: `$.report.details[*].band.elements[*].shape` and other band elements | [Candidate validator](doc:2:engine/validation.ts@0:12000) lists circle, triangle, diamond and rectangle; [candidate PDF adapter](doc:2:adapters/pdf.ts@0:10000) uses `drawEllipse`, `drawRectangle` or `drawSvgPath`. | Adapter defaults missing border width to 1 and border color to `#1e40af`; validator separately checks shape and border values. | Not investigated | Unpinned static schema and adapter observations; no fixture or output comparison. |
| Images: band element `.type` and `.src` | [Candidate validator](doc:2:engine/validation.ts@0:12000) lists image elements; [candidate PDF adapter](doc:2:adapters/pdf.ts@0:10000) tests `el.src.startsWith('data:image/png')` to select `embedPng` or `embedJpg`. | Adapter catches embedding failures with a band/element decode error and centers an aspect-ratio-preserving fit. This selection does not establish schema acceptance. | Not investigated | Static adapter observation only; no image fixture execution or verified PDF. |
| Charts: band element `.chart` | [Candidate validator](doc:2:engine/validation.ts@0:12000) checks chart fields; [candidate PDF adapter](doc:2:adapters/pdf.ts@0:10000) imports `chartPng` and embeds its result. The [renderer](doc:2:charts/renderChart.ts@10000:1253) uses `canvas.toDataURL('image/png')`. | Validator checks aggregation, sorting, limit and options; chart output and defaults remain unknown. | Not investigated | Unpinned static source only; no retained chart fixture result or comparison. |
| PDF output from `$.report` and `$.datasets` | Candidate bridge, layout and adapter source traces are recorded in the baseline. | Candidate adapter uses standard PDF fonts, PNG/JPEG embedding and layout-based caching; complete behavior remains unverified. | Not investigated | Static, unpinned source only; native save, dependency closure, output fixtures and visual comparisons remain unresolved. |

### Retained validation evidence

The following literal conditions are from the supplied, unpinned candidate `engine/validation.ts`, byte offset 6200 onward. `doc:2` locators are supplementary and are not accessible to repository readers; the full source and its revision were not supplied in this repository. These excerpts establish static conditions only, not execution or .NET compatibility.

```ts
if (!['sum', 'average', 'count', 'min', 'max'].includes(String(chart.aggregation)))
  throw new Error('Invalid chart aggregation.');
if (!['source', 'ascending', 'descending'].includes(String(chart.sort)))
  throw new Error('Invalid chart sort.');
const limit = number(chart.limit, 1, 200, 'Chart limit');
if (!Number.isInteger(limit)) throw new Error('Invalid chart limit.');
for (const key of ['showLegend', 'showLabels', 'showGrid'])
  if (typeof chart[key] !== 'boolean') throw new Error('Invalid chart option.');
```

The same chart block checks `color` and `background` against `/^#[0-9a-fA-F]{6}$/`; optional `categoryColors` is an object with at most 1000 entries, labels checked by `text(..., 10000)`, and colors checked against that same expression. The excerpt begins inside the binding loop, so its opening condition is not retained.

```ts
if (el.type === 'shape') {
  if (!['circle', 'triangle', 'diamond', 'rectangle'].includes(String(el.shape)))
    throw new Error('Invalid shape.');
  if (!/^#[0-9a-fA-F]{6}$/.test(String(el.borderColor)))
    throw new Error('Invalid border color.');
  number(el.borderWidth, 0, 12, 'Border width');
}
// Separately, for any element:
if (el.borderColor !== undefined && !/^#[0-9a-fA-F]{6}$/.test(String(el.borderColor)))
  throw new Error('Invalid border color.');
if (el.borderWidth !== undefined) number(el.borderWidth, 0, 12, 'Border width');
```

The helper implementation and complete source context are not reproduced here; the supplied validator does not establish a selected baseline. Other claims that depend solely on inaccessible `doc:2` locators, including detailed adapter behavior and test assertions, remain unverified by repository readers unless independently retained elsewhere in these documents.

### Retained table, adapter and fixture evidence

These excerpts are from the unpinned candidate and show static checks and assertions, not execution or authoritative compatibility. `engine/validation.ts` (byte offsets 7800–11900; source lines within 1–250) contains:

```ts
const rows = number(table.rows, 1, 20, 'Table rows');
const columns = number(table.columns, 1, 12, 'Table columns');
if (!Number.isInteger(rows) || !Number.isInteger(columns) || rows * columns > 80)
  throw new Error('Maximum 80 cells per table.');
number(table.width, 0.12 * columns, 30, 'Table width');
number(table.rowHeight, 0.15, 1, 'Row height');
```

The optional dimension checks include:

```ts
if (!Array.isArray(table.rowHeights) || table.rowHeights.length !== table.rows)
  throw new Error('Invalid row heights.');
table.rowHeights.forEach((height) => number(height, 0.15, 1, 'Row height'));
// ...
if (!Array.isArray(table.columnWidths) || table.columnWidths.length !== table.columns)
  throw new Error('Invalid column widths.');
const widths = table.columnWidths.map((width) =>
  number(width, 0.12, 30, 'Column width'),
);
if (Math.abs(widths.reduce((sum, width) => sum + width, 0) - Number(table.width)) > 0.001)
  throw new Error('Column widths do not match the table.');
```

The candidate `number` helper rejects non-numbers, non-finite values and values outside the inclusive bounds. Units and rendered behavior remain unknown. The ellipsis marks omitted context.

`adapters/pdf.ts` (byte offsets 5900–6800; source lines within 1–200) contains:

```ts
} else if (el.type === 'line') {
  // Match CSS border-top: the stroke occupies the area below the top edge.
  sheet.drawLine({
    start: { x, y: top - height / 2 },
    end: { x: x + width, y: top - height / 2 },
    thickness: height,
    color: ink,
  });
} else if (el.type === 'box')
  sheet.drawRectangle({
    x: x + (el.borderWidth ?? 0) / 2,
    y: top - height + (el.borderWidth ?? 0) / 2,
    width: width - (el.borderWidth ?? 0),
    height: height - (el.borderWidth ?? 0),
    color: ink,
    borderColor: el.borderColor ? color(el.borderColor) : undefined,
    borderWidth: el.borderWidth ?? 0,
  });
```

`tests/rectangle-shapes.test.ts` (lines 13–22) contains:

```ts
test('old standalone rectangles upgrade while table cell boxes remain unchanged',()=>{
 const project=createBlankProject('Rectangles');
 const box=makeElement('box',{id:'rectangle',x:.3,y:.1,width:2,height:.4});
 const cell=makeElement('box',{id:'table-cell',groupId:'table'});
 project.report.header!.elements=[box,cell];upgradeRectangles(project.report);
 const rectangle=project.report.header!.elements[0];assert.equal(rectangle.type,'shape');assert.equal(rectangle.shape,'rectangle');
 assert.equal(rectangle.x,box.x);assert.equal(rectangle.style.color,box.style.color);
 assert.equal(project.report.header!.elements[1],cell);
 assert.doesNotThrow(()=>validateProject(project));
});
```

`tests/fixtures/footerWhitespace.ts` (lines 19–21, byte offset 1100) contains:

```ts
report.pageFooter!.height = report.page.height - bandsOf(report).filter(band => band.id !== report.pageFooter!.id).reduce((sum, band) => sum + band.height, 0);
report.pageFooter!.elements = [makeElement('line', { id: 'footer-line', y: report.pageFooter!.height - .38, width: 7, height: .01 }),
  makeElement('text', { id: 'page', text: 'Page [PAGE_NUMBER] of [PAGE_COUNT]', y: report.pageFooter!.height - .26, height: .2, width: 3 })];
```

The test assertions and fixture inputs are not evidence that tests ran. Other claims depending solely on inaccessible `doc:2` locators remain unverified by repository readers. Earlier descriptions of assertions in `footer-whitespace.test.ts`, `charts.test.ts`, `relations.test.ts` and `preview-settings.test.ts` are unverified: their source excerpts and execution results are not retained. No behavioral discrepancy with authoritative documentation has been established. Unassessed features are not compatibility claims.
