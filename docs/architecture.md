# Architecture boundaries

## Status

The production library currently exposes `IntelligentReportStudio.LibraryInfo`; the example and layer directories are placeholders. This document establishes the dependency contract for future work. Report loading, validation, typed data, relations, expressions, layout, PDF generation and the AWB example are not implemented. No TypeScript compatibility has been established. The proposed public API types below are not existing capabilities. A future feature whose absence could affect output must report a descriptive error rather than silently produce an incomplete PDF.

The architecture checker is owned by the separate architecture-test activity. Its source is not present in this candidate. The A2 delivery reviewed at commit `04c2d709507c85d5183f078193231b0e5edf2a43` is on a separate branch; its integration and joint verification with this document remain pending. The review found its namespace mapping and layer rules consistent with this contract, but did not establish that the full architecture test set passes.

## Responsibilities and dependency directions

All layers currently belong to the `IntelligentReportStudio` production assembly. An arrow means that a source type may depend on a target type; it does not require that dependency.

| Source | Responsibility | Permitted production dependencies |
| --- | --- | --- |
| Application | Public entry points, use-case coordination and composition of services with repository adapters. | Application, Services, Repository, Models.Input, Models.Output |
| Services | Report-processing rules and the ports needed by those rules. | Services, Models.Input, Models.Output |
| Repository | File, resource and output adapters; implements ports owned by Services. | Repository, Services, Models.Input, Models.Output |
| Models.Input | Definitions, caller-supplied data, parameters and other input-side contracts. | Models.Input |
| Models.Output | Results and output-side contracts. | Models.Output |

Same-layer dependencies are permitted. Models must not depend on Application, Services or Repository. Services must not depend on Application or Repository. Repository must not depend on Application. Models.Input and Models.Output must not depend on one another. Standard .NET dependencies are permitted subject to the restrictions below.

Services declares a port when a real service needs it. Repository adapters implement those Services-owned ports; Services must not reference an adapter or an interface owned by Repository. Application selects and connects implementations. Do not create ports, adapters or models solely to populate the diagram.

Input models represent caller-supplied information; output models represent results. Conversion between them belongs in Services or Application. Future generation must not mutate caller-owned inputs or accidentally share mutable per-generation state. These are requirements for future implementations, not claims about current generation behavior.

## Namespace mapping for the architecture test

The checker contract classifies types by declared namespace, not source directory. Match the exact namespace or its descendants separated by a dot, and match the more specific namespaces before the root.

| Declared namespace | Layer |
| --- | --- |
| `IntelligentReportStudio.Models.Input` and descendants | Models.Input |
| `IntelligentReportStudio.Models.Output` and descendants | Models.Output |
| `IntelligentReportStudio.Services` and descendants | Services |
| `IntelligentReportStudio.Repository` and descendants | Repository |
| `IntelligentReportStudio.Application` and descendants | Application |
| Exactly `IntelligentReportStudio` | Application |

Thus the existing `IntelligentReportStudio.LibraryInfo` is Application. Future types declared directly in the root namespace, including the proposed `ReportDefinition`, `ReportRequest`, `ReportGenerator`, `ReportData`, `ReportTable`, `ReportColumn` and `ReportDataType`, are Application regardless of file location or visibility. These names are proposals, not implemented types. A type that must follow input or output model rules must be declared in the corresponding model namespace; a root-namespace facade remains Application.

Other production namespaces must be reported as unclassified until explicitly mapped, rather than silently excluded. The checker should include non-public and nested production types, assigning nested and compiler-generated types to their owning layer. Reconcile this mapping, the dependency table and the implemented checker together before claiming enforcement; changing a directory alone does not change a type's layer.

## Prohibited dependencies

The production library must not depend on UI or hosting frameworks, including WPF, WinForms, WinUI, MAUI, Avalonia, Blazor or ASP.NET Core. Relevant identities include WPF assemblies, `System.Windows.Forms`, `Microsoft.UI.Xaml`, `Microsoft.Maui`, `Avalonia`, and `Microsoft.AspNetCore` including `Microsoft.AspNetCore.Components`. Review assembly identity as well as namespace: a `System.Windows` namespace alone does not establish that a type belongs to WPF.

Production must not depend on test assemblies, including the solution's unit, integration, behavior and compatibility test assemblies or test frameworks such as xUnit. Test projects may depend on the production library.

Production must not embed, invoke or depend on an executable TypeScript or JavaScript engine or Node.js runtime. Examples include Jint, ClearScript, Jurassic and V8.Net; this list is illustrative, not exhaustive. Reading JSON is allowed. A controlled C# implementation of report expressions is a future requirement.

The checker must use an enforceable dependency policy that does not assume a finite list of engine names is exhaustive. New external production dependencies require review against these restrictions; a compiled-reference test alone cannot prove that an unknown dependency is not an engine.

## Checker coverage and limitations

The architecture-test activity is intended to inspect the compiled production assembly, classify its types, check forbidden layer edges and prohibited external dependencies, and report the source, target and violated rule. Its intended coverage includes type signatures, base types and interfaces, fields, generic arguments and method body references to the extent supported by its implementation. Generic constraint traversal must terminate for recursive constraints such as `T : IComparable<T>`. The positive test must include the current root-namespace type rather than pass because no production types were classified.

The review of A2 commit `04c2d709507c85d5183f078193231b0e5edf2a43` reports that its controlled compiled fixtures detect forbidden references, but the supplied result covers only one fixture test. It does not establish that the production-assembly check or the remaining architecture tests pass. The review also reports that the checker identifies unsupported reference forms in its source. Verify the exact supported and unsupported forms against the checker ultimately integrated; the checker source is unavailable in this candidate.

An earlier A2 candidate, `da96e211a4f0475affce026c23d37bdf241507ef`, was reported to inspect local variables, exception handlers and IL operands as well as signatures, and to leave attributes, call-site signatures, custom modifiers, exported types and unmanaged entry points unsupported. These observations describe that earlier candidate and must not be assumed to describe the integrated checker without inspection.

The review of `04c2d709` found that its standard-assembly policy recognizes only DLLs beside the executing core runtime. It can therefore reject a permitted standard .NET dependency delivered elsewhere as requiring review. The contract permits standard .NET dependencies subject to the prohibited categories above; reconcile the checker policy with that contract while retaining review of unknown external dependencies. Neither the review nor this document establishes integration or a passing production probe.

Compiled-reference analysis cannot by itself establish the absence of reflection by name, dynamically loaded assemblies, native or subprocess execution, configuration-driven dependencies, or references removed by compilation. Inspect project references, packages, runtime configuration and relevant source separately. A passing architecture test does not prove report behavior, compatibility or complete runtime independence.

## Reproducible negative verification

Run this procedure in a disposable working copy after the architecture-test activity has been integrated. Retain the outputs and candidate identity; do not commit the probe.

1. From the repository root, run `dotnet test tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj --filter 'FullyQualifiedName~Architecture'`. Confirm that at least one architecture test is discovered and that the full selected architecture test set passes. A zero-test run is not evidence.
2. Add a temporary production C# file under `src/IntelligentReportStudio`:

   ```csharp
   namespace IntelligentReportStudio.Services
   {
       internal sealed class BoundaryProbeService { }
   }

   namespace IntelligentReportStudio.Models.Input
   {
       internal sealed class BoundaryProbeInput
       {
           private readonly IntelligentReportStudio.Services.BoundaryProbeService service = new();
       }
   }
   ```

3. Run the same command with a rebuild. Confirm that an architecture test is discovered and fails with an actionable diagnostic identifying the Models.Input-to-Services dependency. A build, restore or discovery failure does not demonstrate detection.
4. Remove the temporary file and rerun the command. Confirm that the architecture tests are discovered and pass again. Retain all three outputs.

This probe verifies one forbidden field dependency only. Controlled fixtures for signatures, generic arguments and constraints, interfaces, method bodies and prohibited dependency categories are needed to substantiate their respective coverage. Reconcile the implementation and this contract if the result differs. No execution of this procedure is claimed here.
