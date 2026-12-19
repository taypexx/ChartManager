using ChartManager.Static;
using CustomAlbums.Utilities;
using System.Diagnostics;
using System.IO.Compression;
using System.Text;

namespace ChartManager.Managers;

internal static class SystemManager
{
    internal static DirectoryInfo MainDirectory;
    internal static DirectoryInfo TempDirectory;

    internal static DirectoryInfo CopyDirectoryRecursively(string sourcePath, string targetPath)
    {
        var info = new DirectoryInfo(targetPath);
        info.Create();

        foreach (var dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
        {
            _ = Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
        }

        foreach (var filePath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
        {
            File.Copy(filePath, filePath.Replace(sourcePath, targetPath), true);
        }

        return info;
    }

    internal static string GetFromZip(ZipArchive zip, string fileName)
    {
        var entry = zip.GetEntry(fileName);
        using var reader = new StreamReader(entry.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    internal static byte[] GetBytesFromZip(ZipArchive zip, string fileName)
    {
        var entry = zip.GetEntry(fileName);
        using var stream = entry.Open().ToMemoryStream();
        return stream.ReadFully();
    }

    internal static void WriteToZip(ZipArchive zip, string fileName, string data)
    {
        var oldEntry = zip.GetEntry(fileName);
        oldEntry?.Delete();

        var newEntry = zip.CreateEntry(fileName, CompressionLevel.NoCompression);

        using var writer = new StreamWriter(newEntry.Open(), Encoding.UTF8);
        writer.Write(data);
    }

    internal static void WriteBytesToZip(ZipArchive zip, string fileName, byte[] data)
    {
        var oldEntry = zip.GetEntry(fileName);
        oldEntry?.Delete();

        var newEntry = zip.CreateEntry(fileName, CompressionLevel.NoCompression);
        using var stream = newEntry.Open();
        stream.Write(data, 0, data.Length);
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
            Log.Error($"Failed to start the process {fileName}", ex);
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
            Log.Error($"Failed to start the process {process} {args}", ex);
        }
    }

    internal static void Init()
    {
        MainDirectory = Directory.CreateDirectory("UserData/" + Main.ModName);
        TempDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ChartManager"));
    }

    internal static void Cleanup()
    {
        MainDirectory.Delete(recursive: true);
        TempDirectory.Delete(recursive: true);
    }
}
