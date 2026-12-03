using Mono.Cecil;
using Mono.Cecil.Cil;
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
        Assert.DoesNotContain(errors, e => e.Contains("AllowedInput"));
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
    [InlineData("Node.js", "Example", true)]
    [InlineData("System.Text.Json", "System.Text.Json", false)]
    public void Architecture_prohibited_dependencies_are_identified(string assembly, string ns, bool forbidden)
    {
        Assert.Equal(forbidden, ArchitectureInspector.ForbiddenExternal(assembly, ns) != null);
    }
}

// Coverage: type bases, interfaces, generic constraints and arguments, field/property/event
// and method signatures, locals, exception handlers, and IL type/member operands. Attributes,
// call-site signatures (calli), custom modifiers, exported types and unmanaged entry points are
// not fully inspected. Reflection by name, dynamic loading, native calls and subprocesses cannot
// be established by compiled-reference analysis. Review these forms and project dependencies
// separately; update docs/architecture.md when integrating this check.
internal static class ArchitectureInspector
{
    private const string Root = "IntelligentReportStudio";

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

    private static bool Allowed(string source, string target) => source == target || source switch
    {
        "Application" => true,
        "Services" => target is "Models.Input" or "Models.Output",
        "Repository" => target is "Services" or "Models.Input" or "Models.Output",
        _ => false
    };

    internal static string? ForbiddenExternal(string assembly, string ns)
    {
        if (new[] { "PresentationFramework", "PresentationCore", "WindowsBase", "System.Xaml", "System.Windows.Forms", "Microsoft.UI.Xaml", "Microsoft.Maui", "Avalonia", "Microsoft.AspNetCore", "xunit", "nunit", "Microsoft.VisualStudio.TestPlatform", "Microsoft.VisualStudio.QualityTools", "Jint", "Jurassic", "Microsoft.ClearScript", "ClearScript", "Node", "Node.js" }.Any(x => In(assembly, x)) ||
            assembly.EndsWith("Tests", StringComparison.OrdinalIgnoreCase)) return "prohibited assembly";
        if (new[] { "System.Windows.Forms", "Microsoft.UI.Xaml", "Microsoft.Maui", "Avalonia", "Microsoft.AspNetCore", "Xunit", "NUnit", "Jint", "Jurassic", "Microsoft.ClearScript", "ClearScript", "NodeJS" }.Any(x => In(ns, x))) return "prohibited namespace";
        // System.Windows also contains non-WPF platform types; its assembly identity decides.
        return null;
    }

    internal static List<string> Inspect(AssemblyDefinition assembly, IEnumerable<TypeDefinition> types)
    {
        var errors = InspectTypes(types, assembly.Name.Name);
        foreach (var reference in assembly.MainModule.AssemblyReferences)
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
            void Check(TypeReference? target)
            {
                if (target == null) return;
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
