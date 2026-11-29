using Xunit;

namespace IntelligentReportStudio.UnitTests;

public class LibraryInfoTests
{
    [Fact]
    public void Name_ReturnsLibraryName()
    {
        Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
    }
}
