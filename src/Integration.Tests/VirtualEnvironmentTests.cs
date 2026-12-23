using CSnakes.Runtime.Python;

namespace Integration.Tests;

public class VirtualEnvironmentTests(PythonEnvironmentFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public void Test_PthFilesInSitePackagesAreProcessed()
    {
        using (GIL.Acquire())
        {
            using var module = Import.ImportModule(EditableInstallSimulator.ModuleName);
            Assert.NotNull(module);
        }
    }
}
