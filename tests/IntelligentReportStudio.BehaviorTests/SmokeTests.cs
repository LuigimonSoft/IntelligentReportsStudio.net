using Xunit;

namespace IntelligentReportStudio.BehaviorTests;

public class SmokeTests
{
    [Fact]
    public void Library_is_accessible() => Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
}
