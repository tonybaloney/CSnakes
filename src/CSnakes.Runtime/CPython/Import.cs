using CSnakes.Runtime.Python;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace CSnakes.Runtime.CPython;

internal unsafe partial class CPythonAPI
{
    internal enum OptimizationLevel
    {
        Default = -1,
        None = 0,
        RemoveAssertions = 1,
        RemoveAssertionsAndDocStrings = 2,
    }

    /// <summary>
    /// Import a module and return a reference to it.
    /// </summary>
    /// <param name="name">The module name</param>
    /// <returns>A new reference to module `name`</returns>
    internal static PyObject Import(string name)
    {
        nint pyName = AsPyUnicodeObject(name);
        nint module = PyImport_Import(pyName);
        Py_DecRefRaw(pyName);
        return PyObject.Create(module);
    }

    internal static PyObject Import(string name, ReadOnlySpan<byte> u8Code, string path, OptimizationLevel optimizationLevel = OptimizationLevel.Default)
    {
        using var pyPath = PyObject.From(path);
        using var codeObject = PyObject.Create(Py_CompileStringObject(u8Code, pyPath, InputType.Py_file_input, IntPtr.Zero, optimizationLevel));
        using var pyName = PyObject.From(name);
        return PyObject.Create(PyImport_ExecCodeModuleObject(pyName, codeObject, pyPath, pyPath));
    }

    /// <summary>
    /// Call <c>site.addsitedir</c> so that the <c>.pth</c> files in the directory are processed.
    /// </summary>
    /// <param name="path">The site-packages directory</param>
    internal static void AddSiteDirectory(string path)
    {
        using (GIL.Acquire())
        {
            using var site = Import("site");
            using var addSiteDir = PyObject.Create(GetAttr(site, "addsitedir"));
            using var pyPath = PyObject.From(path);
            using var result = addSiteDir.Call(pyPath);
        }
    }

    internal static PyObject ReloadModule(PyObject module)
    {
        nint reloaded = PyImport_ReloadModule(module);
        return PyObject.Create(reloaded);
    }

    protected static nint GetBuiltin(string name)
    {
        nint pyName = AsPyUnicodeObject("builtins");
        nint pyAttrName = AsPyUnicodeObject(name);
        nint module = PyImport_Import(pyName);
        nint attr = PyObject_GetAttrRaw(module, pyAttrName);
        if (attr == IntPtr.Zero)
        {
            throw PyObject.ThrowPythonExceptionAsClrException();
        }
        Py_DecRefRaw(pyName);
        Py_DecRefRaw(pyAttrName);
        return attr;
    }

    /// <summary>
    /// Import and return a reference to the module `name`
    /// </summary>
    /// <param name="name">The name of the module as a PyUnicode object.</param>
    /// <returns>A new reference to module `name`</returns>
    [LibraryImport(PythonLibraryName)]
    internal static partial nint PyImport_Import(nint name);


    [LibraryImport(PythonLibraryName)]
    private static partial nint PyImport_ExecCodeModuleObject(PyObject name, PyObject co, PyObject pathname, PyObject cpathname);

    /// <summary>
    /// Reload a module. Return a new reference to the reloaded module, or NULL with an exception set on failure (the module still exists in this case).
    /// </summary>
    /// <param name="module"></param>
    /// <returns></returns>
    [LibraryImport(PythonLibraryName)]
    internal static partial nint PyImport_ReloadModule(PyObject module);

    [LibraryImport(PythonLibraryName, StringMarshalling = StringMarshalling.Custom, StringMarshallingCustomType = typeof(ReadOnlySpanMarshaller<byte, byte>))]
    private static partial nint Py_CompileStringObject(ReadOnlySpan<byte> code, PyObject filename, InputType start, nint flags = 0, OptimizationLevel opt = OptimizationLevel.Default);
}
