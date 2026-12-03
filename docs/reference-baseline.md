# Reference baseline

## Selection status

**Unselected.** The supplied evidence does not identify an authoritative TypeScript repository or immutable revision. A source-backed report-to-PDF inventory remains blocked until that source is identified and made available.

| Required evidence | Status |
|---|---|
| Authoritative source identifier or repository URL | Unknown; request identification and access from the project owner. The .NET repository is not evidence of the TypeScript source location. |
| Full immutable commit SHA | Unknown. |
| Retrieval date | Unknown; retrieval of the authoritative source is not evidenced. |
| License | Unknown. |
| Build and runtime prerequisites | Unknown. |
| Reference fixture command | Unknown; no reference fixture execution is evidenced. |

## Discovery evidence

The approved design identifies `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a discovery location. The supplied authorized index for that location lists ten approved project design and sprint documents, reports no further results, and is not truncated. Its listing covers indexed files only. The supplied search results for `.ts`, `TypeScript`, `fixture`, `pdf`, and `schema` contain no references; these are index results and do not establish that the source does not exist elsewhere. The supplied requirements identify TypeScript as the functional reference but do not identify its repository or revision.

The source owner must identify the authoritative source and provide access. Once available, record the immutable revision and retrieval details above and link each source observation to a path and line range at that revision.

## Report-to-PDF execution path

The report entry point, processing stages, PDF adapter, and transitive layout, font, image, and other dependencies are **unknown**. No commit-pinned source evidence is available, so the required execution path has not been located. Filenames listed in the requirements are investigation targets, not confirmed modules or an execution graph.

Trace the entry point to the PDF adapter, including imported layout and pagination code, font selection and measurement, image handling, and other rendering dependencies. Record pinned source links, package versions and licenses, required resources, fixture inputs and outputs, environment, and the exact reproducible command. Do not select a baseline until its identity and revision are substantiated.

## Documentation and observed behavior

The requirements describe desired .NET behavior and identify TypeScript as the functional reference. No reference execution is supplied, so discrepancies between documentation and actual behavior are **unknown**, not absent. Record each future discrepancy with the documentation claim, pinned source or fixture, observed result, and reproduction environment.

See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md).
