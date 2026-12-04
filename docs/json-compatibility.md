# JSON compatibility inventory

The reference baseline is **unselected**; see [reference baseline](reference-baseline.md). The facts below are static observations of the supplied local TypeScript candidate, not approved compatibility claims or results of executing fixtures. Its reported local commit is qualified in the baseline document.

## Schema and versions

`doc:2:engine/types.ts` declares `Project`, `ReportDefinition`, datasets, bands, elements, parameters and relations. `doc:2:engine/validation.ts` implements validation and normalization; no standalone JSON Schema has been identified in the inspected evidence. `core.ts` calls `validateProject` when loading saved projects and in `templateOnly` when preparing saved templates.

The inspected validator requires project `version` and report `version` to equal `1`. It accepts a missing project `schemaVersion` or value `1`, rejects other values, and returns `schemaVersion: 1`. These are local source rules, not a statement about every released application version. `templateOnly` writes `version: 1` and uses the existing schema version or `1`. Supported versions of an authoritative release remain unverified.

## Representative fixture

`doc:2:tests/fixtures/legacyProject.ts`, `createSampleProject`, constructs a version 1 project without `schemaVersion`, with invoice and address datasets, grouped detail, expressions, a table and page footer. It is a TypeScript fixture factory rather than a supplied saved JSON or observed output. Its dataset construction depends on `data/tables.ts` and its report construction on the builder. No fixture was run; expected output and approved comparison method remain unknown. `examples/awb/README.md` in this .NET candidate is a placeholder, not a reference fixture.

## Local source observations

| JSON path or operation | Source observation and boundary |
|---|---|
| `$.saveData` | `types.ts` describes a false default. `core.ts` saves dataset rows only when it is exactly `true`; otherwise `templateOnly` saves empty arrays. Validation accepts an omitted flag or a boolean. |
| `$.datasets[*].schema.fields` and `$.datasets[*].data` | The validator allows at most 20 datasets, 100 fields per dataset and 10,000 rows per dataset. Declared field types are text, number and boolean; missing or null declared values are accepted. Other row values must be primitive or null. Date conversion and numeric precision parity are not established. |
| `$.report.details[*].dataset` | An empty string denotes an unbound detail; validation rejects grouping on it. `layout.ts` renders an unbound detail once using an empty row. A bound detail with no rows can render a literal `emptyMessage`. |
| `$.report.page` and margins | The validator requires width 3–30, height 3–40 and margins 0–10, with at least 0.5 remaining in each dimension. The layout rejects insufficient header/footer capacity. Units and all layout effects require further investigation. |
| `$.report.details[*].band.elements[*].src` | Validation permits an empty source or embedded base64 PNG/JPEG data; the adapter attempts PNG for PNG sources and JPEG otherwise and reports decode failures. Resource availability and actual decoding have not been tested here. |
| `$.parameters[*]` | The validator checks identifiers, dataset/field references, type and operator. `layoutOf` uses supplied values, then parameter value, then default value, then empty string; required, boolean, number and date checks are applied there. Filtering and serialization require further inspection. |
| Unknown properties and malformed JSON | Project validation constructs a normalized top-level object, while report and dataset validators clone their inputs. Complete treatment of unknown nested properties and parse errors remains unassessed. |

`types.ts` defines default text style values for `makeElement`: size 10, bold and italic false, left alignment, color `#243c34`, wrapping enabled and text format. These are constructor defaults; the validator requires the corresponding style fields and does not establish that missing saved fields receive them.

## Discrepancies and pending evidence

The earlier inventory treated versions and fixture identity as unknown; the supplied candidate now provides the local rules and fixture above. This does not resolve the authority or runtime behavior of that candidate. No behavioral discrepancy with authoritative user documentation has been established. Inspect the remaining validator, schema consumers and fixtures, execute representative cases, and compare observed behavior with documentation before making compatibility claims.
