# JSON compatibility inventory

The TypeScript baseline is **unselected**; see [reference baseline](reference-baseline.md). Project requirements and proposed examples do not establish reference behavior. No authoritative engine schema or report fixture is included in the supplied evidence.

| Inventory item | Evidence and status |
|---|---|
| Schema source | Unknown; no authoritative schema or source location has been identified. |
| Version mechanism | Unknown, including whether a version field exists. |
| Supported versions | Unknown; no version is claimed compatible. |
| Representative fixtures | Unknown; no reference report fixture or expected output was supplied. `examples/awb/README.md` is a placeholder, not an AWB fixture. |
| Defaults | Unknown; no reference defaults have been observed. |
| Edge cases | Unknown, including missing properties, null values, malformed input, unknown properties, and unsupported versions. |

The requirements call for loading JSON, validating its structure and version, and matching dataset identifiers to input tables. These are product requirements, not verified JSON paths or reference schema rules. The example API and identifiers in those requirements are illustrative, not reference fixtures.

## Evidence needed

At the selected immutable revision, identify the schema declarations and parser or validator, cite source paths and lines, and determine the version mechanism and supported versions. Identify representative fixtures and record inputs, commands, expected and observed results, and environment. Exercise defaults and edge cases before documenting them as observed behavior.

No comparison between reference behavior and documentation has been performed. Discrepancies are unknown; record evidence for any found rather than assuming agreement.
