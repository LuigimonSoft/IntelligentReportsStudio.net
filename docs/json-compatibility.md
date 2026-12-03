# JSON compatibility inventory

The TypeScript baseline is **unselected**; see [reference baseline](reference-baseline.md). The entries below distinguish project requirements from verified reference behavior. No JSON schema or report fixture from the authoritative engine was supplied.

| Inventory item | Evidence and status |
|---|---|
| Schema source | Unknown; no authoritative schema or source location has been identified. |
| Version mechanism | Unknown, including whether a version field exists. |
| Supported versions | Unknown; no version is claimed compatible. |
| Representative fixtures | Unknown; no reference report fixture or expected output was supplied. `examples/awb/README.md` is a placeholder, not an AWB fixture. |
| Defaults | Unknown; no reference defaults have been observed. |
| Edge cases | Unknown, including missing properties, null values, malformed input, unknown properties, and unsupported versions. |

The approved requirements call for loading JSON, validating its structure and version, and matching dataset identifiers to input tables. These are product requirements, not verified JSON paths or reference schema rules. The example API and data identifiers in those requirements are illustrative and are not reference fixtures.

## Evidence needed

At the selected immutable revision, identify the schema declarations and parser or validator, cite their source paths and lines, and determine the version mechanism and supported versions. Identify representative fixtures and record inputs, commands, expected and observed results, and environment. Exercise defaults and edge cases before documenting them as observed behavior.

No comparison between reference behavior and documentation has been performed. Discrepancies are therefore unknown; record evidence for any found rather than assuming agreement.
