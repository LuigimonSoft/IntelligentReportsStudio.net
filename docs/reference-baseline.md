# Reference baseline

## Selection status

**Unselected.** The supplied materials do not identify an authoritative TypeScript repository or immutable revision. The report-to-PDF path and compatibility target cannot yet be verified.

| Required evidence | Status |
|---|---|
| Authoritative source identifier or repository URL | Unknown; obtain it from the project owner. |
| Full immutable commit SHA | Unknown. No TypeScript revision was supplied. |
| Retrieval date | Unknown; no authoritative source retrieval is evidenced. |
| License | Unknown. |
| Build and runtime prerequisites | Unknown. |
| Reference fixture command | Unknown; no reference fixture execution is evidenced. |

The supplied discovery location is `/Volumes/Samsung_T5/Carlos/Aprendizaje/dotnet/IntelligentReportsStudio.net.Docs`. A supplied directory listing identifies approved project documents there, but does not establish a TypeScript source repository. The approved architecture document describes that location as a discovery source and explicitly leaves the repository and revision unverified. Searches of the supplied reference index for `TypeScript` and `fixture` returned no references. These observations do not prove that a source repository does not exist elsewhere.

## Report-to-PDF execution path

The entry point, processing stages, PDF adapter, and transitive layout, font, image, and other dependencies are **unknown**. No commit-pinned source evidence is available. Names listed in the approved requirements as possible TypeScript modules are search targets, not verified paths or an execution graph.

Once the owner identifies the authoritative source, retrieve and record its full commit SHA, license, prerequisites, and fixture command. Trace the actual entry point through the PDF adapter and all relevant transitive dependencies; link each source path and line range at that commit. Record fixture inputs and outputs, including any environment-dependent resources.

## Documentation and observed behavior

The requirements describe desired .NET behavior and identify TypeScript as the functional reference. They are not evidence that the reference currently behaves that way. No reference execution or observed discrepancy is available, so differences between documentation and behavior remain **unknown**. Record each future discrepancy with the documentation claim, pinned source or fixture, actual result, and reproduction environment; do not infer an absence of discrepancies from this inventory.

See [JSON compatibility](json-compatibility.md) and the [feature matrix](feature-matrix.md) for the corresponding unknowns.
