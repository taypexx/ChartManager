using ChartManager.Managers;
using Il2CppSystem.IO;
using MelonLoader;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace ChartManager.Static;

internal enum FormatGroup
{
    All, Cover, Demo, Music, Map, Info, Talk, Cinema, Video
}

internal static class FileDialog
{
    private static readonly Dictionary<FormatGroup, string> FormatGroupDescriptions = new()
    {
        [FormatGroup.All] = "Chart files (cover.png\0demo.ogg\0demo.mp3\0music.ogg\0music.mp3\0map?.bms\0info.json\0map?.talk\0cinema.json\0*.mp4)\0cover.png\0demo.ogg\0demo.mp3\0music.ogg\0music.mp3\0map?.bms\0info.json\0map?.talk\0cinema.json\0*.mp4",
        [FormatGroup.Cover] = "Cover file (cover.png)\0cover.png",
        [FormatGroup.Demo] = "Demo file (demo.ogg\0demo.mp3)\0demo.ogg\0demo.mp3",
        [FormatGroup.Music] = "Music file (music.ogg\0music.mp3)\0music.ogg\0music.mp3",
        [FormatGroup.Map] = "Map file (map?.bms)\0map?.bms",
        [FormatGroup.Info] = "Info file (info.json)\0info.json",
        [FormatGroup.Talk] = "Dialog file (map?.talk)\0map?.talk",
        [FormatGroup.Cinema] = "Cinema config file (cinema.json)\0cinema.json",
        [FormatGroup.Video] = "Cinema video file (*.mp4)\0*.mp4"
    };

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct OPENFILENAME
    {
        internal uint lStructSize;
        internal IntPtr hwndOwner;
        internal IntPtr hInstance;

        [MarshalAs(UnmanagedType.LPWStr)]
        internal string lpstrFilter;

        internal uint nMaxCustFilter;
        internal uint nFilterIndex;

        [MarshalAs(UnmanagedType.LPWStr)]
        internal string lpstrFile;
        internal uint nMaxFile;

        internal uint nMaxFileTitle;

        [MarshalAs(UnmanagedType.LPWStr)]
        internal string lpstrInitialDir;

        [MarshalAs(UnmanagedType.LPWStr)]
        internal string lpstrTitle;

        internal uint Flags;
        internal ushort nFileOffset;
        internal ushort nFileExtension;

        [MarshalAs(UnmanagedType.LPWStr)]
        internal string lpstrDefExt;

        internal IntPtr lCustData;
        internal IntPtr lpfnHook;

        [MarshalAs(UnmanagedType.LPWStr)]
        internal string lpTemplateName;

        internal IntPtr pvReserved;
        internal uint dwReserved;
        internal uint FlagsEx;
    }

    internal static class NativeFileDialog
    {
        [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)]
        internal static extern bool GetOpenFileNameW(ref OPENFILENAME ofn);

        [DllImport("comdlg32.dll")]
        internal static extern uint CommDlgExtendedError();
    }

    internal static void OpenFile(Action<string> onOpen, FormatGroup[] formats, string title = "Select a file", string? directory = null)
    {
        var filter = string.Empty;
        for (var i = 0; i < formats.Length; i++)
        {
            filter += FormatGroupDescriptions[formats[i]] + "\0";
        }

        OpenFile_(onOpen, filter, title, directory);
    }

    internal static void OpenFile(Action<string> onOpen, FormatGroup format, string title = "Select a file", string? directory = null)
    {
        var filter = FormatGroupDescriptions[format] + "\0";

        OpenFile_(onOpen, filter, title, directory);
    }

    private static void OpenFile_(Action<string> onOpen, string filter, string title, string? directory = null)
    {
        if (directory == null)
        {
            directory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        var ofn = new OPENFILENAME
        {
            lStructSize = (uint)Marshal.SizeOf<OPENFILENAME>(),
            hwndOwner = IntPtr.Zero,

            lpstrFilter = filter,

            nFilterIndex = 1,

            lpstrFile = new(' ', 32768),
            nMaxFile = 32768,

            lpstrTitle = title,
            lpstrInitialDir = directory,

            Flags = 0x00001000 |  // FILEMUSTEXIST
                    0x00000800 |  // PATHMUSTEXIST
                    0x00000008 |  // NOCHANGEDIR
                    0x00080000    // EXPLORER
        };

        if (NativeFileDialog.GetOpenFileNameW(ref ofn))
        {
            string path = ofn.lpstrFile.ToString();
            onOpen.Invoke(path);
        }
        else
        {
            uint error = NativeFileDialog.CommDlgExtendedError();
            if (error != 0) Log.Error($"Dialog error: 0x{error:X}");
        }
    }
}