# JSON compatibility inventory

The [reference baseline](reference-baseline.md) is **unselected**. The indexed TypeScript files are an unverified local candidate; the excerpts below retain static source evidence, not execution results or .NET compatibility claims. No source-to-commit association has been established.

## Schema and versions

The candidate index contains `doc:2:engine/validation.ts`. Its opening excerpt contains the following report validation check:

```ts
export function validateReport(input: unknown): ReportDefinition {
  const report = object(input);
  if (report.version !== 1) throw new Error('Unsupported report version.');
```

The same candidate excerpt checks `report.id` and `report.title` as strings of at most 200 characters; the helper permits empty strings. If `report.formulas` is present, it must be an array of at most 100 entries. Formula names have syntax, uniqueness and reserved-name checks, and expressions must be nonblank, at most 2048 characters and pass `validateExpression`. These are static observations from `doc:2:engine/validation.ts` (offset 0), not an executed validation result. The version check likewise does not establish authoritative supported versions or successful execution. The authoritative schema source, any standalone JSON Schema, project-level version mechanism, schema-version migration and supported release versions remain unknown. Previous claims about `$.version` and `$.schemaVersion` require retained source evidence before they can be relied upon.

## Candidate page and section validation

The unpinned [validation excerpt](doc:2:engine/validation.ts@0:12000) contains these static checks on the report object passed to `validateReport`. Paths below are relative to that object; in a project they are under `$.report`. They are candidate observations, not authoritative schema rules or executed results.

- `$.report.page.width` is a finite number from 3 through 30, and `$.report.page.height` from 3 through 40. Each `$.report.page.margins.{top,right,bottom,left}` is finite and between 0 and 10; the remaining width and height must each be at least 0.5.
- `$.report.details` must be an array containing 1–20 entries.
- Across bands checked by the validator, at most 100 sections and eight nested subsection levels are allowed. Each band has a height from 0.05 through 30 and at most 200 elements; section and element IDs must be nonempty and unique within the checked set.
- A band's optional `pageBreakBefore` must be boolean; it cannot be true in nested `sections` (depth greater than zero). Root section page breaks are not prohibited by this check.

Units, behavior outside these checks, authoritative acceptance, and execution remain unverified.

## Representative candidate fixtures

The following excerpts are retained from indexed fixture factories. Imported helper implementations and generated output are not retained, and neither fixture has a documented execution result here.

`doc:2:tests/fixtures/legacyProject.ts` includes:

```ts
.data('addresses')
// ...
.data('invoice')
// ...
.groupBy('category')
// ...
concepts.band.elements = createTable(
  datasets.find((dataset) => dataset.id === 'invoice')!,
  7,
);
concepts.band.height = 0.7;
return { version: 1, report, datasets };
```

The returned object shown omits `schemaVersion`; this does not establish that an omitted version is accepted. The generated invoice table replaces earlier invoice detail elements. Its contents and the datasets depend on imported helpers.

`doc:2:tests/fixtures/footerWhitespace.ts` includes:

```ts
export function whitespaceProject(count = 3) {
  const project = createBlankProject('Footer whitespace');
  // ...
  detail.dataset = 'rows';
  // ...
  project.datasets = [{ id: 'rows', name: 'Rows', schema: { fields: [{ name: 'description', type: 'text' }] }, data: Array.from({ length: count }, (_, index) => ({ description: `Item ${index + 1}` })) }];
  return project;
}
```

The default count of three is a fixture argument default, not a report schema default. The fixture also calculates page-footer height from the other bands; behavior of the imported constructors and layout is unknown.

## Relationship query fixture

The candidate `doc:2:tests/model-records.test.ts` constructs `$.datasets` and `$.relations` with `from.dataset`, `from.field`, `to.dataset`, `to.field` and `cardinality: '1:n'`. Its static assertions expect chained INNER JOINs, sorting and limiting, a city filter, an equality filter group and seven columns even with an empty root dataset. Its input includes null join keys, but the assertions do not isolate their behavior. A second test expects `$.dataModel.rootDataset` to select the default query root and an explicit `table` option to override it. These are test inputs and assertions for candidate model queries, not proof of execution, report rendering, authoritative behavior or .NET compatibility.

## Defaults, edge cases and discrepancies

The unpinned [candidate core excerpt](doc:2:core.ts@0:16384) shows `templateOnly` constructing `version: 1` and `schemaVersion: project.schemaVersion ?? 1`, preserving `saveData` when defined and cloning dataset records only when `saveData === true`; otherwise it supplies empty arrays. It passes the constructed project to `validateProject`, whose effects are not established by this excerpt. In `layoutOf`, parameter validation selects the first non-nullish value from `args.values[parameter.id]`, `parameter.value`, `parameter.defaultValue`, and `''`, then converts it to a trimmed string. A required empty value is rejected; nonempty boolean, number and date values receive type-specific checks. This is static, unpinned candidate evidence, not proof of execution, authoritative behavior, or the values eventually used by expression evaluation.

For independent review, the supplied `core.ts` excerpt at byte offset 6200 contains this parameter fallback and required-value check:

```ts
const value = String(args.values?.[parameter.id] ?? parameter.value ?? parameter.defaultValue ?? '').trim();
if (parameter.required && !value) throw new Error(`Required parameter: ${parameter.label}`);
```

The fixture and validator snippets above are retained candidate evidence. `doc:2` locators are supplementary and unavailable to repository readers. The full `templateOnly` implementation, the relationship-query test assertions, and the page and section checks described above are not retained here or linked to a resolvable immutable source; treat those detailed observations as unverified pending independently accessible evidence. The authoritative schema and source revision remain unknown.

The candidate excerpts do not establish validator defaults, dataset limits, handling of nulls or unknown properties generally, image decoding, or layout edge cases. Earlier claims about these behaviors remain unverified. No discrepancy between observed behavior and authoritative documentation has been established; both authoritative documentation and reproducible behavioral results are needed for comparison. See the [feature matrix](feature-matrix.md) for the remaining investigation leads.
