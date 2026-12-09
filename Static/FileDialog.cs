using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ChartManager.Static;

internal enum FormatGroup
{
    All, Chart, ChartPack, Cover, Demo, Music, Map, Info, Talk, Cinema, Video
}

internal static class FileDialog
{
    private static IntPtr CurrentWindowHandle => Process.GetCurrentProcess().MainWindowHandle;

    private static readonly Dictionary<FormatGroup, string> FormatGroupDescriptions = new()
    {
        [FormatGroup.All] =
        "Chart files\0cover.png;demo.ogg;demo.mp3;music.ogg;music.mp3;map?.bms;info.json;map?.talk;cinema.json;*.mp4",

        [FormatGroup.Chart] =
        "Chart (*.mdm)\0*.mdm",

        [FormatGroup.ChartPack] =
        "Chart pack (*.mdp)\0*.mdp",

        [FormatGroup.Cover] =
        "Cover file (*.png)\0cover.png",

        [FormatGroup.Demo] =
        "Demo file (*.ogg, *.mp3)\0demo.ogg;demo.mp3",

        [FormatGroup.Music] =
        "Music file (*.ogg, *.mp3)\0music.ogg;music.mp3",

        [FormatGroup.Map] =
        "Map file (*.bms)\0map?.bms",

        [FormatGroup.Info] =
        "Info file (*.json)\0info.json",

        [FormatGroup.Talk] =
        "Dialog file (*.talk)\0map?.talk",

        [FormatGroup.Cinema] =
        "Cinema config (*.json)\0cinema.json",

        [FormatGroup.Video] =
        "Video file (*.mp4)\0*.mp4"
    };

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct OPENFILENAME
    {
        internal uint lStructSize;
        internal IntPtr hwndOwner;
        internal IntPtr hInstance;

        internal IntPtr lpstrFilter;
        internal IntPtr lpstrCustomFilter;
        internal uint nMaxCustFilter;
        internal uint nFilterIndex;

        internal IntPtr lpstrFile;
        internal uint nMaxFile;

        internal IntPtr lpstrFileTitle;
        internal uint nMaxFileTitle;

        internal IntPtr lpstrInitialDir;
        internal IntPtr lpstrTitle;

        internal uint Flags;
        internal ushort nFileOffset;
        internal ushort nFileExtension;

        internal IntPtr lpstrDefExt;

        internal IntPtr lCustData;
        internal IntPtr lpfnHook;
        internal IntPtr lpTemplateName;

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

    private static string BuildFilter(IEnumerable<FormatGroup> formats)
    {
        var sb = new StringBuilder();

        foreach (var format in formats)
        {
            _ = sb.Append(FormatGroupDescriptions[format]);
            _ = sb.Append('\0');
        }

        _ = sb.Append('\0');

        return sb.ToString();
    }

    internal static void OpenFile(Action<string> onOpen, FormatGroup[] formats, string title = "Select a file", string? directory = null)
    {
        _ = Task.Run(async () =>
        {
            OpenFile_(onOpen, BuildFilter(formats), title, directory);
        });
    }

    internal static void OpenFile(Action<string> onOpen, FormatGroup format, string title = "Select a file", string? directory = null)
    {
        _ = Task.Run(async () =>
        {
            OpenFile_(onOpen, BuildFilter(new[] { format }), title, directory);
        });
    }

    private static IntPtr AllocUnicode(string value)
    {
        return Marshal.StringToHGlobalUni(value);
    }

    private static void OpenFile_(Action<string> onOpen, string filter, string title, string? directory = null)
    {
        var filterPtr = IntPtr.Zero;
        var titlePtr = IntPtr.Zero;
        var directoryPtr = IntPtr.Zero;
        var fileBuffer = IntPtr.Zero;

        try
        {
            directory ??= Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            const int bufferSize = 32768;

            filterPtr = AllocUnicode(filter);
            titlePtr = AllocUnicode(title);
            directoryPtr = AllocUnicode(directory);

            fileBuffer = Marshal.AllocHGlobal(bufferSize * 2);

            // Initialize the output buffer.
            for (var i = 0; i < bufferSize; i++)
                Marshal.WriteInt16(fileBuffer, i * 2, 0);

            var ofn = new OPENFILENAME
            {
                lStructSize = (uint)Marshal.SizeOf<OPENFILENAME>(),

                hwndOwner = CurrentWindowHandle,
                hInstance = IntPtr.Zero,

                lpstrFilter = filterPtr,
                lpstrCustomFilter = IntPtr.Zero,
                nMaxCustFilter = 0,
                nFilterIndex = 1,

                lpstrFile = fileBuffer,
                nMaxFile = bufferSize,

                lpstrFileTitle = IntPtr.Zero,
                nMaxFileTitle = 0,

                lpstrInitialDir = directoryPtr,
                lpstrTitle = titlePtr,

                Flags = 0x00001000 |
                        0x00000800 |
                        0x00000008 |
                        0x00080000
            };

            if (NativeFileDialog.GetOpenFileNameW(ref ofn))
            {
                var path = Marshal.PtrToStringUni(fileBuffer);
                if (!string.IsNullOrEmpty(path))
                {
                    Dispatcher.Do(() =>
                    {
                        onOpen.Invoke(path);
                    });
                }
            }
            else
            {
                var error = NativeFileDialog.CommDlgExtendedError();
                if (error != 0) Log.Error($"Dialog error: 0x{error:X}");
            }
        }
        finally
        {
            if (filterPtr != IntPtr.Zero)
                Marshal.FreeHGlobal(filterPtr);

            if (titlePtr != IntPtr.Zero)
                Marshal.FreeHGlobal(titlePtr);

            if (directoryPtr != IntPtr.Zero)
                Marshal.FreeHGlobal(directoryPtr);

            if (fileBuffer != IntPtr.Zero)
                Marshal.FreeHGlobal(fileBuffer);
        }
    }
}