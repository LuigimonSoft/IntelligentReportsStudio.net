# Architecture boundaries

## Status

The production library currently exposes `IntelligentReportStudio.LibraryInfo`; the example and layer directories are placeholders. This document establishes the dependency contract for future work. Report loading, validation, typed data, relations, expressions, layout, PDF generation and the AWB example are not implemented. No TypeScript compatibility has been established. The proposed public API types below are not existing capabilities. A future feature whose absence could affect output must report a descriptive error rather than silently produce an incomplete PDF.

The architecture checker belongs to the separate architecture-test activity A2. Its supplied delivery is commit `6fc39deecd8de144c8ba24d246badb17a0b473ab`. The supplied A2 attempt 5 record reports one selected test passed and then the architecture group passed: 25 passed, none failed or skipped. That record identifies verified base `499ff6cd8a04e2d025e340fa221fea00ad702bda` and a file fingerprint; it does not establish technical approval, integration of A1 and A2, or joint verification of this document against an integrated candidate. Integration and joint verification remain pending.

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

The checker classifies types by declared namespace, not source directory. Layer namespaces match exactly or by descendants separated by a dot; the root namespace matches exactly. Namespace matching for layers is case-sensitive.

| Declared namespace | Layer |
| --- | --- |
| `IntelligentReportStudio.Models.Input` and descendants | Models.Input |
| `IntelligentReportStudio.Models.Output` and descendants | Models.Output |
| `IntelligentReportStudio.Services` and descendants | Services |
| `IntelligentReportStudio.Repository` and descendants | Repository |
| `IntelligentReportStudio.Application` and descendants | Application |
| Exactly `IntelligentReportStudio` | Application |

Thus the existing `IntelligentReportStudio.LibraryInfo` is Application. Future types declared directly in the root namespace, including the proposed `ReportDefinition`, `ReportRequest`, `ReportGenerator`, `ReportData`, `ReportTable`, `ReportColumn` and `ReportDataType`, are Application regardless of file location or visibility. These names are proposals, not implemented types. A type that must follow input or output model rules must be declared in the corresponding model namespace; a root-namespace facade remains Application.

Other production namespaces must be reported as unclassified until explicitly mapped, rather than silently excluded. The supplied checker includes non-public and nested production types and classifies nested types by their outermost declaring type. Reconcile this mapping, the dependency table and the integrated checker before claiming enforcement; changing a directory alone does not change a type's layer.

## Prohibited dependencies

The production library must not depend on UI or hosting frameworks, including WPF, WinForms, WinUI, MAUI, Avalonia, Blazor or ASP.NET Core. Relevant identities include WPF assemblies, `System.Windows.Forms`, `Microsoft.UI.Xaml`, `Microsoft.Maui`, `Avalonia`, and `Microsoft.AspNetCore` including `Microsoft.AspNetCore.Components`. Review assembly identity as well as namespace: a `System.Windows` namespace alone does not establish that a type belongs to WPF.

Production must not depend on test assemblies, including the solution's unit, integration, behavior and compatibility test assemblies or test frameworks such as xUnit. Test projects may depend on the production library.

Production must not embed, invoke or depend on an executable TypeScript or JavaScript engine or Node.js runtime. Examples include Jint, ClearScript, Jurassic and V8.Net; this list is illustrative, not exhaustive. Reading JSON is allowed. A controlled C# implementation of report expressions is a future requirement.

The checker must use an enforceable dependency policy that does not assume a finite list of engine names is exhaustive. New external production dependencies require review against these restrictions; a compiled-reference test alone cannot prove that an unknown dependency is not an engine.

## Checker coverage and limitations

The supplied A2 source uses Mono.Cecil to inspect the compiled production assembly. It checks production type classification and layer edges, as well as external assembly references even when no type reference is found. It traverses nested types, base types, interfaces, generic arguments and constraints, field, property, event and method signatures, local variables, exception handlers, and IL type, field and method operands. Recursive generic constraints are guarded by a visited set. Diagnostics identify the source and target and the violated layer or external-dependency rule where applicable. The production test explicitly checks that `LibraryInfo` is classified as Application. Separate compiled fixtures exercise several forbidden forms and permitted cases.

The supplied implementation does not fully inspect attributes, call-site signatures (`calli`), custom modifiers, exported types or unmanaged entry points. Compiled-reference analysis cannot establish the absence of reflection by name, dynamically loaded assemblies, native or subprocess execution, configuration-driven dependencies, or references removed by compilation. Inspect project references, packages, runtime configuration and relevant source separately. A passing architecture test does not prove report behavior, compatibility or complete runtime independence.

The historical review of A2 commit `04c2d709507c85d5183f078193231b0e5edf2a43` found a policy based on DLLs beside the executing core runtime that could reject other standard .NET assemblies. The subsequent reviewed candidate `c0b116774d8a7387aa02e0361addcf6114dc4de9` used framework reference names derived from `ResolveReferences`; the supplied current A2 source for delivery `6fc39deecd8de144c8ba24d246badb17a0b473ab` also uses that mechanism. Its test project embeds the resolved `Microsoft.NETCore.App` reference-assembly names. The checker first rejects recognized prohibited identities, then accepts names in that list and reports other external assemblies as requiring review. This matches the contract's intended treatment of standard framework references and unknown external dependencies, subject to the actual resolved reference list and the limitations above. It is not a general proof that every allowed framework dependency is safe or that every runtime engine invocation is detected.

The A2 test record above is evidence for its separate delivery, not evidence that the negative procedure below was performed or that the combined activities have passed integration review.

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
