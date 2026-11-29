using Xunit;

namespace IntelligentReportStudio.BehaviorTests;

public class LibraryIdentityTests
{
    [Fact]
    public void GivenLibrary_WhenNameIsRequested_ThenItsNameIsReturned()
    {
        Assert.Equal("IntelligentReportStudio", LibraryInfo.Name);
    }
}
