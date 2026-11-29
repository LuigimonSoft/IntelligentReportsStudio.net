using Xunit;

namespace IntelligentReportStudio.IntegrationTests;

public class LibraryReferenceTests
{
    [Fact]
    public void LibraryName_IsAvailableToConsumer()
    {
        Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
    }
}
