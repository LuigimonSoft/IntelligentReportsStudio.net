using Xunit;

namespace IntelligentReportStudio.IntegrationTests;

public class SmokeTests
{
    [Fact]
    public void Library_is_accessible() => Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
}
