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

### Additional retained candidate evidence

These literal excerpts are from unpinned candidate files; line ranges identify the original files, while ellipses and comments mark omitted lines. They support static observations only, and `doc:2` locators remain unavailable to repository readers.

`engine/validation.ts`, lines 1–125 (page and band checks):

```ts
const width = number(page.width, 3, 30, 'Page width');
const height = number(page.height, 3, 40, 'Page height');
for (const key of ['top', 'right', 'bottom', 'left']) number(margins[key], 0, 10, 'Margen');
const contentWidth = width - Number(margins.left) - Number(margins.right);
if (contentWidth < 0.5 || height - Number(margins.top) - Number(margins.bottom) < 0.5)
  throw new Error('Margins leave no room on the page.');
if (!Array.isArray(report.details) || !report.details.length || report.details.length > 20)
  throw new Error('Between 1 and 20 data sections are required.');
// In band(input, depth = 0):
if (depth > 8 || ++sectionCount > 100)
  throw new Error('Maximum 100 sections and 8 subsection levels.');
uniqueId(band.id);
number(band.height, 0.05, 30, 'Section height');
if (band.pageBreakBefore !== undefined && typeof band.pageBreakBefore !== 'boolean')
  throw new Error('Invalid page break setting.');
if (depth > 0 && band.pageBreakBefore === true)
  throw new Error('Page breaks are available only for root sections.');
if (!Array.isArray(band.elements) || band.elements.length > 200)
  throw new Error('Maximum 200 elements per section.');
```

The same excerpt's `uniqueId` rejects empty or duplicate IDs; each element passes through it as well. The excerpt ends during the element check.

`core.ts`, lines 1–110 (`templateOnly`, with no omitted statements inside the function):

```ts
export function templateOnly(project: Project): Project {
  return validateProject({
    version: 1,
    schemaVersion: project.schemaVersion ?? 1,
    report: structuredClone(project.report),
    ...(project.saveData !== undefined ? { saveData: project.saveData } : {}),
    datasets: project.datasets.map(({ id, name, schema, data }) => ({
      id,
      name,
      schema: structuredClone(schema),
      data: project.saveData === true ? structuredClone(data) : [],
    })),
    ...(project.dataSource
      ? { dataSource: { name: project.dataSource.name } }
      : {}),
    ...(project.relations ? { relations: project.relations } : {}),
    ...(project.dataModel ? { dataModel: project.dataModel } : {}),
    ...(project.parameters
      ? { parameters: serializableParameters(project.parameters) }
      : {}),
  });
}
```

`tests/model-records.test.ts`, lines 6–29, constructs three datasets with null join keys and two `1:n` relations, then contains these assertions (the first test's setup and unrelated mutation check are omitted):

```ts
const plan = modelQueryPlan(project,{table:'Invoice',limit:2});
assert.match(plan.sql,/INNER JOIN \[Details\]/); assert.match(plan.sql,/INNER JOIN \[Addresses\]/);
const result = modelRecords(project,{table:'Invoice',sort:{column:'Details.value',direction:'asc'},limit:1});
assert.equal(result.rows.length,1); assert.equal(result.rows[0]['Addresses.city'],'Madrid');
assert.deepEqual(modelRecords(project,{table:'Invoice',filters:{'Addresses.city':'Paris'}}).rows.map(row => row['Details.value']),['z']);
assert.equal(modelRecords(project,{table:'Invoice',groups:[{id:'f',columns:['Addresses.city'],operator:'eq',word:'Paris'}]}).rows.length,1);
project.datasets[0].data = [];
assert.equal(modelRecords(project,{table:'Invoice'}).columns.length,7);
// In the second test, dataModel.rootDataset is 'b':
assert.equal(modelQueryPlan(project).tables[0].id,'b');
assert.equal(modelQueryPlan(project,{table:'a'}).tables[0].id,'a');
```

These assertions are not test results. The authoritative schema and source revision remain unknown.

The candidate excerpts do not establish validator defaults, dataset limits, handling of nulls or unknown properties generally, image decoding, or layout edge cases. Earlier claims about these behaviors remain unverified. No discrepancy between observed behavior and authoritative documentation has been established; both authoritative documentation and reproducible behavioral results are needed for comparison. See the [feature matrix](feature-matrix.md) for the remaining investigation leads.
