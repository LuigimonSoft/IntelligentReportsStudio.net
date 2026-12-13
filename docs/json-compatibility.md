# JSON compatibility inventory

The reference baseline is **unselected**; see [reference baseline](reference-baseline.md). The following are static observations of the supplied local candidate, not executed results or compatibility claims. Its local commit does not establish commit-pinned contents for these files.

## Schema and versions

`doc:2:engine/types.ts` declares `Project`, `ReportDefinition`, datasets, sections, elements, parameters and relations. `doc:2:engine/validation.ts`, `validateProject`, `validateReport` and `validateDatasets`, implements validation and normalization. No standalone JSON Schema has been identified in the inspected evidence.

The candidate validator requires `$.version` and `$.report.version` to equal `1`. It accepts an absent `$.schemaVersion` or value `1`, rejects other values and returns `schemaVersion: 1`. The types describe missing schemaVersion as legacy. Supported versions of an authoritative release remain unknown.

## Representative fixture

The inspected `doc:2:tests/fixtures/legacyProject.ts` factory returns `{ version: 1, report, datasets }` without `schemaVersion`. It creates address and invoice detail bands, category grouping, field and arithmetic expressions, a SUM footer, line and box elements, page counters and an invoice table created from `createInitialTables()`. The table replaces the invoice detail's earlier text elements; the exact generated table and dataset contents depend on the imported helpers.

The inspected `doc:2:tests/fixtures/footerWhitespace.ts` factory creates a blank project with header, page header, detail, group header and footer, report footer and page footer bands. It computes page-footer height from the remaining band heights, adds a line and page counters, and supplies a `rows` dataset with a text `description` field; `count` defaults to 3. These are static fixture inputs, not execution or compatibility results. The .NET `examples/awb/README.md` is a placeholder.

## Candidate source observations

| JSON path or operation | Evidence and boundaries |
|---|---|
| `$.saveData` | `types.ts` describes a false default; `validation.ts` accepts an omitted flag or boolean. Earlier inspection attributed row stripping when not true to `core.ts` `templateOnly`; the detailed source is currently compacted and needs rechecking. |
| `$.datasets[*].schema.fields`, `$.datasets[*].data` | `validateDatasets` allows up to 20 datasets, 100 fields and 10,000 rows per dataset. Declared types are text, number and boolean; missing or null declared values are accepted. Row values must be primitive or null. Precision and date conversion parity are unknown. |
| `$.report.details[*].dataset` | `validateProject` rejects grouping an empty dataset binding; `compileReport` renders an unbound detail once with an empty row. A bound detail without rows can render a literal `emptyMessage`. |
| `$.report.page` | `validateReport` requires width 3–30, height 3–40 and margins 0–10, leaving at least 0.5 in each dimension. `compileReport` rejects insufficient header/footer capacity. Complete layout effects remain untested. |
| `$.report.details[*].band.elements[*].src` | `validateReport` accepts an empty source or an embedded base64 PNG/JPEG source. This does not prove the image bytes decode. |
| `$.parameters[*]` | `validateProject` checks IDs, field references, types and operators. `reportParameters.ts` and `previewSettings.ts` use runtime values before stored values, defaults and empty strings. `serializableParameters` removes stored and default values when `saveValue` is false. Layout-specific checks previously attributed to `core.ts` need rechecking. |
| Unknown properties | `validateProject` builds a normalized top-level object; `validateReport` and `validateDatasets` clone their inputs. Complete nested-property and malformed-JSON behavior remains unassessed. |

`types.ts` `defaultTextStyle` gives size 10, bold and italic false, left alignment, color `#243c34`, wrapping enabled and text format to `makeElement`. These are constructor defaults; the validator requires those style fields and does not establish defaults for missing saved fields.

## Discrepancies and pending evidence

Candidate source supplies version rules, and the two inspected fixture factories provide representative static inputs. This does not establish the authority or runtime behavior of the candidate. No behavioral discrepancy with authoritative user documentation has been established. Recheck compacted sources and imported fixture helpers, execute representative cases and compare retained outputs with authoritative documentation before making compatibility claims.
