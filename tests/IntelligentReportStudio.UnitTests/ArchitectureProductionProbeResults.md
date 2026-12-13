# Controlled production dependency probe: observed output

The test assembly and production assembly were rebuilt with `ArchitectureProductionProbe.targets` and `ArchitectureProductionProbe=true`. The build succeeded with 0 warnings and 0 errors. The following selected test was then run with `--no-build`; its exit code was 1:

```text
Con error IntelligentReportStudio.UnitTests.ArchitectureTests.Architecture_production_dependencies_follow_the_contract [15 ms]
Mensaje de error:
 IntelligentReportStudio.Models.Input.ArchitectureProductionProbe -> IntelligentReportStudio.LibraryInfo: forbidden dependency Models.Input -> Application.
Seguimiento de la pila:
   at IntelligentReportStudio.UnitTests.ArchitectureTests.Architecture_production_dependencies_follow_the_contract() in ArchitectureTests.cs:line 15
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)

Con error! - Con error:     1, Superado:     0, Omitido:     0, Total:     1, Duración: 20 ms - IntelligentReportStudio.UnitTests.dll (net10.0)
[xUnit.net 00:00:00.08]     IntelligentReportStudio.UnitTests.ArchitectureTests.Architecture_production_dependencies_follow_the_contract [FAIL]
```

The stack trace path has been shortened to the file name. The failure is the architecture assertion's forbidden-edge diagnostic, rather than a build or discovery failure.

Afterward, `dotnet build tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj -t:Rebuild` ran without probe properties and exited 0:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Then `dotnet test tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj --no-build` exited 0:

```text
Correctas! - Con error:     0, Superado:    26, Omitido:     0, Total:    26, Duración: 27 ms - IntelligentReportStudio.UnitTests.dll (net10.0)
```

This verifies the unit-test project, not the full solution. Reconciliation with the separately delivered architecture document remains pending.
