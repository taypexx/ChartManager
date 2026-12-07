using ChartManager.Data;
using ChartManager.Static;
using System.Diagnostics;
using System.IO.Compression;

namespace ChartManager.Managers;

internal static class SystemManager
{
    internal static DirectoryInfo MainDirectory;

    internal static string GetFromZip(ZipArchive zip, string fileName)
    {
        var entry = zip.GetEntry(fileName);
        using var reader = new StreamReader(entry.Open());
        return reader.ReadToEnd();
    }

    internal static void WriteToZip(ZipArchive zip, string fileName, string data)
    {
        var oldEntry = zip.GetEntry(fileName);
        oldEntry?.Delete();

        var newEntry = zip.CreateEntry(fileName);

        using var writer = new StreamWriter(newEntry.Open());
        writer.Write(data);
    }

    public static void StartProcess(string fileName)
    {
        try
        {
            _ = Process.Start(new ProcessStartInfo()
            {
                FileName = fileName,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to start the process {fileName}: {ex.Message}");
        }
    }

    public static void StartProcess(string process, string args)
    {
        try
        {
            _ = Process.Start(process, args);
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to start the process {process} {args}: {ex.Message}");
        }
    }

    internal static void Init()
    {
        MainDirectory = Directory.CreateDirectory("UserData/" + Main.ModName);
    }

    internal static void Cleanup()
    {
        MainDirectory.Delete(recursive: true);
    }
}
