# Architecture check: production probe

The architecture test inspects the compiled production assembly. To verify its negative path, run the following from the repository root. The opt-in MSBuild import compiles the test-owned probe into the production assembly; it does not change production source. Use a separate worktree or avoid concurrent builds while running this sequence. The final rebuild removes the probe from the build outputs.

```sh
dotnet test tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj --filter 'FullyQualifiedName~IntelligentReportStudio.UnitTests.ArchitectureTests'
dotnet build tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj -t:Rebuild "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/IntelligentReportStudio.UnitTests/ArchitectureProductionProbe.targets" -p:ArchitectureProductionProbe=true
dotnet test tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj --no-build --filter 'FullyQualifiedName=IntelligentReportStudio.UnitTests.ArchitectureTests.Architecture_production_dependencies_follow_the_contract'
dotnet build tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj -t:Rebuild
dotnet test tests/IntelligentReportStudio.UnitTests/IntelligentReportStudio.UnitTests.csproj --no-build
```

The forced rebuild ensures the production assembly contains the probe even when previous outputs are up to date. The third command must fail and identify `ArchitectureProductionProbe`, `IntelligentReportStudio.LibraryInfo`, and `Models.Input -> Application`. The other commands must pass. Always run the rebuild even if the probe command fails for an unexpected reason.

On this candidate, the baseline architecture group passed 25 tests. The injected production assembly failed with the expected source, target, and forbidden edge. After rebuilding without the injection, all 26 unit tests passed. The separate architecture documentation delivery was not present in this branch, so reconciliation and joint verification with that delivery remain outstanding. These results do not establish that the entire solution passed.
