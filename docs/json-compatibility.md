# JSON compatibility inventory

The [reference baseline](reference-baseline.md) is **unselected**. The indexed TypeScript files are an unverified local candidate; the excerpts below retain static source evidence, not execution results or .NET compatibility claims. No source-to-commit association has been established.

## Schema and versions

The candidate index contains `doc:2:engine/validation.ts`. Its opening excerpt contains the following report validation check:

```ts
export function validateReport(input: unknown): ReportDefinition {
  const report = object(input);
  if (report.version !== 1) throw new Error('Unsupported report version.');
```

This establishes the check in that candidate excerpt only; it does not establish authoritative supported versions or successful execution. The authoritative schema source, any standalone JSON Schema, project-level version mechanism, schema-version migration and supported release versions remain unknown. Previous claims about `$.version` and `$.schemaVersion` require retained source evidence before they can be relied upon.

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

## Defaults, edge cases and discrepancies

The candidate excerpts above do not establish validator defaults, dataset limits, handling of nulls or unknown properties, parameter precedence, image decoding, or layout edge cases. Earlier claims about these behaviors lack retained source or test evidence and remain unverified. No discrepancy between observed behavior and authoritative documentation has been established; both authoritative documentation and reproducible behavioral results are needed for comparison. See the [feature matrix](feature-matrix.md) for the remaining investigation leads.
