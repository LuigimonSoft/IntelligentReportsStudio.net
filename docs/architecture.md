# Architecture boundaries

## Status

The solution currently contains a library, an example placeholder, and test projects. `IntelligentReportStudio.LibraryInfo` identifies the library; it is not a report engine. The layer boundaries below are the contract for future implementation. The architecture checker is a separate activity and is not present in the supplied candidate. Its implementation, coverage, and negative verification must be reviewed against this contract when integrated.

Report definition loading, validation, typed data, relations, expressions, layout, PDF generation, and the AWB example are not implemented. No TypeScript compatibility has been established. Proposed API names and future behavior in the design are not existing capabilities. When implemented, a feature whose absence could affect output must report a descriptive error rather than silently produce an incomplete PDF.

## Responsibilities and dependency directions

All layers currently belong to the `IntelligentReportStudio` production assembly. An arrow means a source type may depend on a target type; it does not require that dependency to exist.

| Source | Responsibility | Permitted production dependencies |
| --- | --- | --- |
| Application | Public entry points, use-case coordination, and composition of services with repository adapters. | Application, Services, Repository, Models.Input, Models.Output |
| Services | Report-processing rules and ports needed by those rules, including validation, relations, expressions, planning, and rendering as these are implemented. | Services, Models.Input, Models.Output |
| Repository | File, resource, and output adapters; implements ports owned by Services. | Repository, Services, Models.Input, Models.Output |
| Models.Input | Definitions, supplied data, parameters, and other input-side contracts. | Models.Input |
| Models.Output | Results and output-side contracts. | Models.Output |

Same-layer dependencies are permitted. Models must not depend on Application, Services, or Repository. Services must not depend on Application or Repository. Repository must not depend on Application. Input and output models must not depend on one another. Standard .NET dependencies are allowed subject to the prohibited dependencies below.

Services declares a port only when a real service needs it. Repository adapters implement those service-owned ports; Services must never reference an adapter or an interface owned by Repository. Application is the composition boundary that selects and connects implementations. No port, adapter, or model is introduced solely to fill out this diagram.

Input models represent caller-supplied information; output models represent results. A future generation operation must not mutate caller-owned inputs or share mutable per-generation state accidentally. Any conversion between input and output belongs in Services or Application, not in either model namespace. These are requirements for future implementations, not claims about current generation behavior.

## Namespace mapping for the architecture test

Classify types by their **declared namespace**, not by source directory, using exact namespace matches or a match followed by `.` for descendants. Check the more specific namespaces before the root:

| Declared namespace | Classification |
| --- | --- |
| `IntelligentReportStudio.Models.Input` and descendants | Models.Input |
| `IntelligentReportStudio.Models.Output` and descendants | Models.Output |
| `IntelligentReportStudio.Services` and descendants | Services |
| `IntelligentReportStudio.Repository` and descendants | Repository |
| `IntelligentReportStudio.Application` and descendants | Application |
| Exactly `IntelligentReportStudio` | Application |

The existing `IntelligentReportStudio.LibraryInfo` is therefore Application, even though its file is already under `Application`. Future public API types declared directly in `IntelligentReportStudio`, including the proposed `ReportDefinition`, `ReportRequest`, `ReportGenerator`, `ReportData`, `ReportTable`, `ReportColumn`, and `ReportDataType`, are also classified as Application regardless of their file paths. They are proposals, not implemented types. If future input or output types are intended to receive model-layer rules, declare them in the corresponding model namespace; a root-namespace facade remains Application. Public visibility does not change classification.

Other production namespaces under `IntelligentReportStudio` are unclassified and must be reported for an explicit mapping rather than silently excluded. The checker should inspect all production types, including non-public and nested types, and use the owning type's classification for nested and compiler-generated types. Review namespace mapping and this document together whenever the public API or architecture check changes.

## Prohibited dependencies

The production library must not depend on UI or hosting frameworks, including WPF (`System.Windows` and WPF assemblies), WinForms (`System.Windows.Forms`), WinUI (`Microsoft.UI.Xaml`), MAUI (`Microsoft.Maui`), Avalonia, Blazor (`Microsoft.AspNetCore.Components`), or ASP.NET Core (`Microsoft.AspNetCore`). Framework identification must consider assembly identity as well as namespaces: not every `System.Windows` namespace belongs to WPF, so ambiguous platform types require review rather than a blanket assumption based on their name alone.

Production must not depend on test assemblies, including the solution's unit, integration, behavior, and compatibility test assemblies or test frameworks such as xUnit. Test projects may reference the production library.

Production must not embed, invoke, or depend on an executable TypeScript or JavaScript engine or Node.js runtime, including engines such as Jint, ClearScript, or Jurassic. A controlled C# implementation of report expressions is a future requirement; executing arbitrary C#, TypeScript, or JavaScript is not the intended implementation. Reading report JSON is permitted.

## Architecture checker coverage and limitations

The separate architecture-test activity must inspect the compiled production assembly and enforce the mappings and forbidden directions above. Its intended coverage includes type signatures, base types and interfaces, fields, generic arguments, and references in method bodies, to the extent supported by the chosen implementation. It must also check prohibited external dependencies and provide diagnostics identifying the source, target, and violated rule. The positive run must include the current root-namespace type rather than passing because no types were classified.

These are acceptance requirements, not verified checker coverage: no architecture test is present in the supplied candidate, and no negative verification has been run for it. At integration, document the actual supported metadata and IL forms and any exclusions here; do not claim coverage for forms the implementation cannot inspect. Compiled-reference analysis alone cannot establish the absence of runtime reflection by name, dynamically loaded assemblies, native or subprocess execution, configuration-driven dependencies, or dependencies eliminated by compilation. Review project references, packages, runtime configuration, and relevant source separately. A passing architecture test is not proof of report behavior, compatibility, or complete runtime independence.

## Reproducible negative verification

Perform this procedure in a disposable working copy after the architecture-test activity is integrated. Preserve the test output as evidence and do not commit the temporary types.

1. Run `dotnet test tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj --filter 'FullyQualifiedName~Architecture'` from the repository root. Confirm that at least one architecture test is discovered and that it passes. A zero-test run is not evidence.
2. Temporarily add a production C# file under `src/IntelligentReportStudio` containing:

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

3. Run the same command again with a rebuild. Confirm that an architecture test is discovered and fails with an actionable diagnostic identifying the Models.Input-to-Services dependency. A compilation, restore, or discovery failure does not demonstrate detection.
4. Remove the temporary file and rerun the command. Confirm that the architecture tests are discovered and pass again. Retain the positive, negative, and restored outputs with the tested candidate identity.

This probe verifies one forbidden field dependency only. Controlled fixtures for signatures, generic arguments, interfaces, method bodies, and each prohibited dependency category are needed to substantiate the checker's corresponding coverage. If the checker reports a different result, reconcile its implementation and this contract before claiming enforcement.
