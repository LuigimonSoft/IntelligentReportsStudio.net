using Mono.Cecil;
using Xunit;

namespace IntelligentReportStudio.UnitTests;

public class ArchitectureTests
{
    [Fact]
    public void Architecture_production_dependencies_follow_the_contract()
    {
        using var assembly = AssemblyDefinition.ReadAssembly(typeof(LibraryInfo).Assembly.Location);
        var types = ArchitectureInspector.AllTypes(assembly.MainModule.Types).ToArray();
        Assert.Contains(types, t => t.FullName == typeof(LibraryInfo).FullName && ArchitectureInspector.LayerOf(t) == "Application");
        var errors = ArchitectureInspector.Inspect(assembly, types);
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void Architecture_detects_forbidden_compiled_references_and_accepts_permitted_ones()
    {
        using var assembly = AssemblyDefinition.ReadAssembly(typeof(ArchitectureTests).Assembly.Location);
        var fixtures = ArchitectureInspector.AllTypes(assembly.MainModule.Types)
            .Where(t => t.Namespace.StartsWith("IntelligentReportStudio.Models.Input.ArchitectureFixtures", StringComparison.Ordinal)).ToArray();
        var errors = ArchitectureInspector.InspectTypes(fixtures, assembly.Name.Name);
        Assert.Contains(errors, e => e.Contains("ForbiddenField") && e.Contains("Services.ArchitectureFixtures.Service") && e.Contains("Models.Input -> Services"));
        Assert.Contains(errors, e => e.Contains("ForbiddenSignature") && e.Contains("Services.ArchitectureFixtures.Service"));
        Assert.Contains(errors, e => e.Contains("ForbiddenGeneric") && e.Contains("Services.ArchitectureFixtures.Service"));
        Assert.Contains(errors, e => e.Contains("ForbiddenInterface") && e.Contains("Services.ArchitectureFixtures.IPort"));
        Assert.Contains(errors, e => e.Contains("ForbiddenBody") && e.Contains("Services.ArchitectureFixtures.Service"));
        Assert.Contains(errors, e => e.Contains("ForbiddenConstraint") && e.Contains("Services.ArchitectureFixtures.IPort"));
        Assert.DoesNotContain(errors, e => e.Contains("AllowedInput") || e.Contains("RecursiveConstraint"));
    }

    [Theory]
    [InlineData("PresentationFramework", "System.Windows.Controls", true)]
    [InlineData("WindowsBase", "System.Windows", true)]
    [InlineData("System.Runtime", "System.Windows", false)]
    [InlineData("System.Windows.Forms", "System.Windows.Forms", true)]
    [InlineData("Microsoft.UI.Xaml", "Microsoft.UI.Xaml", true)]
    [InlineData("Microsoft.Maui.Controls", "Microsoft.Maui.Controls", true)]
    [InlineData("Avalonia.Base", "Avalonia", true)]
    [InlineData("Microsoft.AspNetCore.Components", "Microsoft.AspNetCore.Components", true)]
    [InlineData("Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Hosting", true)]
    [InlineData("IntelligentReportStudio.IntegrationTests", "Example", true)]
    [InlineData("xunit.core", "Xunit", true)]
    [InlineData("Jint", "Jint", true)]
    [InlineData("Microsoft.ClearScript.V8", "Microsoft.ClearScript", true)]
    [InlineData("Jurassic", "Jurassic", true)]
    [InlineData("V8.Net", "V8.Net", true)]
    [InlineData("Unknown.ScriptEngine", "Unknown", true)]
    [InlineData("Node.js", "Example", true)]
    [InlineData("System.Text.Json", "System.Text.Json", false)]
    [InlineData("System.Collections", "System.Collections.Generic", false)]
    [InlineData("System.Linq", "System.Linq", false)]
    public void Architecture_prohibited_dependencies_are_identified(string assembly, string ns, bool forbidden)
    {
        Assert.Equal(forbidden, ArchitectureInspector.ForbiddenExternal(assembly, ns) != null);
    }

    [Fact]
    public void Architecture_checks_assembly_references_even_without_type_references()
    {
        using var assembly = AssemblyDefinition.CreateAssembly(new AssemblyNameDefinition("Probe", new Version(1, 0)), "Probe", ModuleKind.Dll);
        assembly.MainModule.AssemblyReferences.Add(new AssemblyNameReference("Unknown.ScriptEngine", new Version(1, 0)));
        Assert.Contains(ArchitectureInspector.Inspect(assembly, Array.Empty<TypeDefinition>()), e => e.Contains("Unknown.ScriptEngine") && e.Contains("review"));
    }

    [Fact]
    public void Architecture_classifies_namespaces_and_enforces_all_layer_edges()
    {
        Assert.Equal("Application", ArchitectureInspector.LayerOf(new TypeReference("IntelligentReportStudio", "Root", null, null)));
        Assert.Equal("Models.Input", ArchitectureInspector.LayerOf(new TypeReference("IntelligentReportStudio.Models.Input.Child", "Input", null, null)));
        Assert.Null(ArchitectureInspector.LayerOf(new TypeReference("IntelligentReportStudio.ServicesExtra", "Other", null, null)));
        var layers = new[] { "Application", "Services", "Repository", "Models.Input", "Models.Output" };
        foreach (var source in layers)
        foreach (var target in layers)
        {
            var expected = source == target || source == "Application" ||
                (source == "Services" && (target == "Models.Input" || target == "Models.Output")) ||
                (source == "Repository" && (target == "Services" || target == "Models.Input" || target == "Models.Output"));
            Assert.Equal(expected, ArchitectureInspector.Allowed(source, target));
        }
    }

    [Fact]
    public void Architecture_reports_the_source_and_target_of_a_forbidden_production_reference()
    {
        using var assembly = AssemblyDefinition.CreateAssembly(new AssemblyNameDefinition("ProductionProbe", new Version(1, 0)), "ProductionProbe", ModuleKind.Dll);
        var module = assembly.MainModule;
        var application = new TypeDefinition("IntelligentReportStudio.Application", "ApplicationProbe", TypeAttributes.Public | TypeAttributes.Class, module.TypeSystem.Object);
        var model = new TypeDefinition("IntelligentReportStudio.Models.Input", "ModelProbe", TypeAttributes.Public | TypeAttributes.Class, module.TypeSystem.Object);
        module.Types.Add(application);
        module.Types.Add(model);
        model.Fields.Add(new FieldDefinition("Forbidden", FieldAttributes.Public, application));

        var errors = ArchitectureInspector.Inspect(assembly, ArchitectureInspector.AllTypes(module.Types));

        Assert.Contains(errors, e => e.Contains("IntelligentReportStudio.Models.Input.ModelProbe") &&
            e.Contains("IntelligentReportStudio.Application.ApplicationProbe") &&
            e.Contains("Models.Input -> Application"));
        model.Fields.Clear();
        Assert.Empty(ArchitectureInspector.Inspect(assembly, ArchitectureInspector.AllTypes(module.Types)));
    }
}

// Inspects bases, interfaces, generic constraints and arguments, field/property/event and
// method signatures, locals, exception handlers, and IL type/member operands. Attributes,
// call-site signatures (calli), custom modifiers, exported types and unmanaged entry points are
// not fully inspected. Reflection by name, dynamic loading, native calls and subprocesses cannot
// be established by compiled-reference analysis. Review project dependencies and these forms
// separately, and reconcile docs/architecture.md with the integrated implementation.
internal static class ArchitectureInspector
{
    private const string Root = "IntelligentReportStudio";

    // ResolveReferences supplies the target framework's reference-assembly names at build time,
    // including assemblies not present beside the executing runtime. Prohibited identities are
    // checked first; other external assemblies require explicit review.
    private static readonly HashSet<string> StandardAssemblies = ReadFrameworkReferences();

    private static HashSet<string> ReadFrameworkReferences()
    {
        using var stream = typeof(ArchitectureInspector).Assembly.GetManifestResourceStream("Architecture.FrameworkReferences.txt")
            ?? throw new InvalidOperationException("The .NET framework reference list was not generated by the test project.");
        using var reader = new StreamReader(stream);
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (reader.ReadLine() is { } line)
            if (!string.IsNullOrWhiteSpace(line)) result.Add(Path.GetFileNameWithoutExtension(line.Trim()));
        if (!result.Contains("System.Runtime"))
            throw new InvalidOperationException("The .NET framework reference list is incomplete; inspect ResolveReferences.");
        return result;
    }

    internal static IEnumerable<TypeDefinition> AllTypes(IEnumerable<TypeDefinition> types)
    {
        foreach (var type in types)
        {
            yield return type;
            foreach (var nested in AllTypes(type.NestedTypes)) yield return nested;
        }
    }

    private static bool In(string value, string prefix) =>
        value.Equals(prefix, StringComparison.OrdinalIgnoreCase) || value.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase);

    internal static string? LayerOf(TypeReference type)
    {
        while (type.DeclaringType != null) type = type.DeclaringType;
        var ns = type.Namespace ?? "";
        if (ns == Root) return "Application";
        foreach (var layer in new[] { "Models.Input", "Models.Output", "Services", "Repository", "Application" })
            if (ns == Root + "." + layer || ns.StartsWith(Root + "." + layer + ".", StringComparison.Ordinal)) return layer;
        return null;
    }

    internal static bool Allowed(string source, string target) => source == target || source switch
    {
        "Application" => true,
        "Services" => target is "Models.Input" or "Models.Output",
        "Repository" => target is "Services" or "Models.Input" or "Models.Output",
        _ => false
    };

    internal static string? ForbiddenExternal(string assembly, string ns)
    {
        if (new[] { "PresentationFramework", "PresentationCore", "WindowsBase", "System.Xaml", "System.Windows.Forms", "Microsoft.UI.Xaml", "Microsoft.Maui", "Avalonia", "Microsoft.AspNetCore", "xunit", "nunit", "Microsoft.VisualStudio.TestPlatform", "Microsoft.VisualStudio.QualityTools", "Jint", "Jurassic", "Microsoft.ClearScript", "ClearScript", "V8.Net", "Node", "Node.js" }.Any(x => In(assembly, x)) ||
            assembly.EndsWith("Tests", StringComparison.OrdinalIgnoreCase)) return "prohibited assembly";
        if (new[] { "System.Windows.Forms", "Microsoft.UI.Xaml", "Microsoft.Maui", "Avalonia", "Microsoft.AspNetCore", "Xunit", "NUnit", "Jint", "Jurassic", "Microsoft.ClearScript", "ClearScript", "V8.Net", "NodeJS" }.Any(x => In(ns, x))) return "prohibited namespace";
        // System.Windows alone does not establish WPF; the assembly identity decides.
        return StandardAssemblies.Contains(assembly) ? null : "external assembly requires review before it can be allowed";
    }

    internal static List<string> Inspect(AssemblyDefinition assembly, IEnumerable<TypeDefinition> types)
    {
        var errors = InspectTypes(types, assembly.Name.Name);
        foreach (var module in assembly.Modules)
        foreach (var reference in module.AssemblyReferences)
        {
            var rule = ForbiddenExternal(reference.Name, "");
            if (rule != null) errors.Add($"Assembly {assembly.Name.Name} -> {reference.Name}: {rule}.");
        }
        return errors.Distinct().OrderBy(x => x, StringComparer.Ordinal).ToList();
    }

    internal static List<string> InspectTypes(IEnumerable<TypeDefinition> types, string productionAssembly)
    {
        var errors = new List<string>();
        foreach (var type in types)
        {
            if (type.Name == "<Module>") continue;
            var source = LayerOf(type);
            if (source == null)
            {
                errors.Add($"{type.FullName}: unclassified production namespace; add an explicit mapping.");
                continue;
            }
            var visited = new HashSet<TypeReference>();
            void Check(TypeReference? target)
            {
                if (target == null || !visited.Add(target)) return;
                if (target is GenericParameter parameter)
                {
                    foreach (var constraint in parameter.Constraints) Check(constraint.ConstraintType);
                    return;
                }
                if (target is GenericInstanceType generic)
                    foreach (var argument in generic.GenericArguments) Check(argument);
                if (target is TypeSpecification specification) Check(specification.ElementType);
                if (target.DeclaringType != null) Check(target.DeclaringType);
                var scope = target.Scope as AssemblyNameReference;
                var assemblyName = scope?.Name ?? (target.Scope as ModuleDefinition)?.Assembly?.Name.Name ?? productionAssembly;
                var rule = ForbiddenExternal(assemblyName, target.Namespace ?? "");
                if (rule != null && assemblyName != productionAssembly)
                    errors.Add($"{type.FullName} -> {target.FullName} ({assemblyName}): {rule}.");
                if (assemblyName != productionAssembly) return;
                var destination = LayerOf(target);
                if (destination == null)
                    errors.Add($"{type.FullName} -> {target.FullName}: unclassified production target.");
                else if (!Allowed(source, destination))
                    errors.Add($"{type.FullName} -> {target.FullName}: forbidden dependency {source} -> {destination}.");
            }
            void MethodReferenceTypes(MethodReference method)
            {
                Check(method.DeclaringType);
                Check(method.ReturnType);
                foreach (var p in method.Parameters) Check(p.ParameterType);
                if (method is GenericInstanceMethod instance)
                    foreach (var argument in instance.GenericArguments) Check(argument);
            }
            Check(type.BaseType);
            foreach (var item in type.Interfaces) Check(item.InterfaceType);
            foreach (var item in type.GenericParameters) Check(item);
            foreach (var field in type.Fields) Check(field.FieldType);
            foreach (var property in type.Properties)
            {
                Check(property.PropertyType);
                foreach (var parameter in property.Parameters) Check(parameter.ParameterType);
            }
            foreach (var item in type.Events) Check(item.EventType);
            foreach (var method in type.Methods)
            {
                Check(method.ReturnType);
                foreach (var parameter in method.Parameters) Check(parameter.ParameterType);
                foreach (var parameter in method.GenericParameters) Check(parameter);
                if (!method.HasBody) continue;
                foreach (var local in method.Body.Variables) Check(local.VariableType);
                foreach (var handler in method.Body.ExceptionHandlers) Check(handler.CatchType);
                foreach (var instruction in method.Body.Instructions)
                    switch (instruction.Operand)
                    {
                        case TypeReference reference: Check(reference); break;
                        case FieldReference reference: Check(reference.DeclaringType); Check(reference.FieldType); break;
                        case MethodReference reference: MethodReferenceTypes(reference); break;
                    }
            }
        }
        return errors.Distinct().OrderBy(x => x, StringComparer.Ordinal).ToList();
    }
}
