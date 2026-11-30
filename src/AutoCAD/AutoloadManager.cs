using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Win32;
#if NANOCAD
using Teigha.DatabaseServices;
#else
using Autodesk.AutoCAD.DatabaseServices;
#endif

namespace ZwcadBatchPlot;

/// <summary>




/// </summary>
public static class AutoloadManager
{

    private const string AppKeyName = "AcadBatchPlot";

    private const string AppDescription = "Плагин пакетной печати AutoCAD";

    public static string CurrentDllPath => Assembly.GetExecutingAssembly().Location;

    /// <summary>

    /// </summary>


    public static IReadOnlyList<string> Install(string? dllPath = null)
    {
        dllPath = string.IsNullOrWhiteSpace(dllPath) ? CurrentDllPath : Path.GetFullPath(dllPath);
        var applicationsRoot = GetCurrentCadApplicationsRoot(createIfMissing: true)
            ?? throw new InvalidOperationException("Не найден раздел реестра автозагрузки текущего AutoCAD. Сначала один раз запустите AutoCAD.");

        if (!WriteAutoloadKey(applicationsRoot, dllPath))
        {
            throw new InvalidOperationException("Не удалось записать параметр автозагрузки текущего AutoCAD.");
        }

        return new[] { applicationsRoot };
    }

    /// <summary>

    /// </summary>

    public static int Uninstall()
    {
        var applicationsRoot = GetCurrentCadApplicationsRoot(createIfMissing: false);
        if (applicationsRoot == null)
        {
            return 0;
        }

        using var parent = Registry.CurrentUser.OpenSubKey(applicationsRoot, writable: true);
        if (parent == null)
        {
            return 0;
        }

        try
        {
            parent.DeleteSubKeyTree(AppKeyName, throwOnMissingSubKey: false);
            return 1;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>

    /// </summary>


    public static bool IsInstalled(out string dllPath)
    {
        dllPath = "";
        var applicationsRoot = GetCurrentCadApplicationsRoot(createIfMissing: false);
        if (applicationsRoot == null)
        {
            return false;
        }

        using var key = Registry.CurrentUser.OpenSubKey(applicationsRoot + "\\" + AppKeyName);
        var loader = key?.GetValue("LOADER")?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(loader))
        {
            return false;
        }

        dllPath = loader;
        return true;
    }

    /// <summary>

    /// </summary>


    private static string? GetCurrentCadApplicationsRoot(bool createIfMissing)
    {
        var productRoot = HostApplicationServices.Current?.UserRegistryProductRootKey;
        if (string.IsNullOrWhiteSpace(productRoot))
        {
            return null;
        }

        productRoot = NormalizeHkcuRelativePath(productRoot!);
        if (string.IsNullOrWhiteSpace(productRoot))
        {
            return null;
        }

        var applicationsPath = productRoot + "\\Applications";
        if (createIfMissing)
        {
            using var created = Registry.CurrentUser.CreateSubKey(applicationsPath);
            return created != null ? applicationsPath : null;
        }

        using var existing = Registry.CurrentUser.OpenSubKey(applicationsPath);
        return existing != null ? applicationsPath : null;
    }

    /// <summary>

    /// </summary>



    private static bool WriteAutoloadKey(string applicationsRoot, string dllPath)
    {
        using var key = Registry.CurrentUser.CreateSubKey(applicationsRoot + "\\" + AppKeyName);
        if (key == null)
        {
            return false;
        }

        key.SetValue("DESCRIPTION", AppDescription, RegistryValueKind.String);
        key.SetValue("LOADCTRLS", 2, RegistryValueKind.DWord);
        key.SetValue("LOADER", dllPath, RegistryValueKind.String);
        key.SetValue("MANAGED", 1, RegistryValueKind.DWord);
        return true;
    }

    /// <summary>

    /// </summary>


    private static string NormalizeHkcuRelativePath(string path)
    {
        var normalized = path.Replace('/', '\\').Trim('\\');
        const string hkcuPrefix = @"HKEY_CURRENT_USER\";
        if (normalized.StartsWith(hkcuPrefix, StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized.Substring(hkcuPrefix.Length).Trim('\\');
        }

        return normalized;
    }
}
