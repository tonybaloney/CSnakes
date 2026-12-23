using CSnakes.Runtime.PackageManagement;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Integration.Tests;

/// <summary>
/// Writes a <c>.pth</c> file into the virtual environment the way an editable install does,
/// after the environment has been created and before Python is initialized.
/// </summary>
internal sealed class EditableInstallSimulator(string virtualEnvironmentPath) : IPythonPackageInstaller
{
    public const string ModuleName = "csnakes_editable_module";

    public Task InstallPackagesFromRequirements(string home)
    {
        var sourcePath = Path.Join(virtualEnvironmentPath, "editable_src");
        Directory.CreateDirectory(sourcePath);
        File.WriteAllText(Path.Join(sourcePath, $"{ModuleName}.py"), "");

        var sitePackages = Directory.EnumerateDirectories(virtualEnvironmentPath, "site-packages", SearchOption.AllDirectories)
                                    .First(); // "lib64" can be a symlink to "lib"
        File.WriteAllText(Path.Join(sitePackages, $"_{ModuleName}.pth"), Path.GetFullPath(sourcePath));

        return Task.CompletedTask;
    }

    public Task InstallPackagesFromRequirements(string home, string file) => Task.CompletedTask;

    public Task InstallPackage(string package) => Task.CompletedTask;

    public Task InstallPackages(string[] packages) => Task.CompletedTask;
}
