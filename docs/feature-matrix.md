# Feature matrix

The reference baseline is **unselected**. No engine feature, JSON path, default, or edge case has been established from authoritative TypeScript source or fixtures. The following rows are requirements-based investigation areas, not discovered reference features or compatibility claims. See [reference baseline](reference-baseline.md) and [JSON compatibility](json-compatibility.md).

| Feature or investigation area | JSON path | Source and fixture evidence | Default / edge cases | .NET status | Tests and limitations |
|---|---|---|---|---|---|
| Report loading and schema validation | Unknown | No authoritative source or fixture available; requirements RF-01 describe a target. | Unknown | Not investigated | No reference comparison identified. |
| Tables, columns, data types and relations | Unknown | No authoritative source or fixture available; requirements RF-02 and RF-04 describe targets. | Unknown, including nulls and missing matches | Not investigated | No reference comparison identified. |
| Parameters and expressions | Unknown | No authoritative source or fixture available; requirements RF-05 and RF-06 describe targets. | Unknown, including missing parameters and invalid expressions | Not investigated | No reference comparison identified. |
| Sections, layout and pagination | Unknown | No authoritative source or fixture available; requirements RF-07 describe targets. | Unknown | Not investigated | No reference comparison identified. |
| Text, shapes, images, tables, charts, fonts and styles | Unknown | No authoritative source or fixture available; requirements RF-08 describe targets. | Unknown, including unavailable resources | Not investigated | No reference comparison identified. |
| PDF generation | Unknown | No authoritative source, PDF adapter, or fixture available; requirements RF-09 describe a target. | Unknown | Not investigated | No reference comparison identified; the supplied example is a placeholder. |

The supplied production source contains `LibraryInfo`, and the supplied compatibility test is a library-access smoke test. Neither establishes report behavior or parity. These observations do not establish the result of a test run for this inventory.

For each discovered feature, replace or expand the relevant investigation row with its exact JSON path, commit-pinned source and fixture evidence, observed defaults and edge cases, .NET status, test identifiers, comparison method, and limitations. Statuses are `Not investigated`, `Specified`, `Implemented`, and `Verified`. `Verified` requires a specification, .NET implementation, unit and integration coverage, approved reference comparisons, and documented limitations. No feature is currently assessed as compatible or verified.

No reference behavior has been observed against the documentation, so discrepancies remain unknown. Record any future discrepancy with its evidence and reproduction details.
