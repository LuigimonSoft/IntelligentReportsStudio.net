# Reference baseline

## Selection status

**Unselected.** The supplied evidence does not identify an authoritative TypeScript repository or an immutable revision. No compatibility target has been established.

| Required evidence | Status |
|---|---|
| Authoritative source identifier or repository URL | Unknown; obtain confirmation from the project owner. |
| Full immutable commit SHA | Unknown. |
| Retrieval date | Unknown; retrieval of the authoritative source is not evidenced. |
| License | Unknown. |
| Build and runtime prerequisites | Unknown. |
| Reference fixture command | Unknown; no reference fixture execution is evidenced. |

The approved architecture identifies `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs` as a discovery location, but its contents are not included in the available review evidence. The supplied process outputs list `devsquad-approved` without identifying that location as their working directory. They do not establish what the discovery location contains. The supplied reference index contains approved project documents, not an identified authoritative TypeScript repository. These observations do not establish that the source is unavailable elsewhere.

## Report-to-PDF execution path

The report entry point, processing stages, PDF adapter, and transitive layout, font, image, and other dependencies are **unknown**. No commit-pinned source evidence is available. The module names in the requirements are search targets, not verified paths or an execution graph.

After the owner identifies the authoritative source, record its full commit SHA, retrieval date, license, prerequisites, and exact fixture command. Trace the entry point through the PDF adapter and relevant transitive dependencies, citing source paths and line ranges at that commit. Record fixture inputs, outputs, and environment-dependent resources.

## Documentation and observed behavior

The requirements describe desired .NET behavior and identify TypeScript as the functional reference; they do not establish the reference's actual behavior. No reference execution or observed discrepancy is available, so differences between documentation and behavior remain **unknown**. Record future discrepancies with the documentation claim, pinned source or fixture, actual result, and reproduction environment. The absence of observed discrepancies does not establish agreement.

See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md).
