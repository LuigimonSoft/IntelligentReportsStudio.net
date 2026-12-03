namespace IntelligentReportStudio.Services.ArchitectureFixtures
{
    internal interface IPort { }
    internal sealed class Service : IPort { }
}

namespace IntelligentReportStudio.Models.Input.ArchitectureFixtures
{
    using IntelligentReportStudio.Services.ArchitectureFixtures;

    internal sealed class AllowedInput { public string Value { get; set; } = ""; }
    internal sealed class ForbiddenField { private Service? value; }
    internal sealed class ForbiddenSignature { public Service? Run() => null; }
    internal sealed class ForbiddenGeneric { public List<Service> Values { get; } = new(); }
    internal sealed class ForbiddenInterface : IPort { }
    internal sealed class ForbiddenBody { public object Run() => new Service(); }
    internal sealed class RecursiveConstraint<T> where T : IComparable<T> { }
    internal sealed class ForbiddenConstraint<T> where T : IComparable<T>, IPort { }
}
