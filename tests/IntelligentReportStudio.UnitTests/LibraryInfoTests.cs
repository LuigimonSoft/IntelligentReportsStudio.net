using Xunit;

namespace IntelligentReportStudio.UnitTests;

public class LibraryInfoTests
{
    [Fact]
    public void Name_identifies_the_library()
    {
        Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
    }
}
