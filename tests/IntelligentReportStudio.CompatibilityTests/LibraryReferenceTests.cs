using Xunit;

namespace IntelligentReportStudio.CompatibilityTests;

public class LibraryReferenceTests
{
    [Fact]
    public void LibraryName_IsAvailableToConsumer()
    {
        Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
    }
}
