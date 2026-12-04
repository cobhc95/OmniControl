using Microsoft.Win32;

namespace OmniControl.Core.Engine;
using OmniControl.Core.Engine.Mouse;

/// Answers "is a full-screen game in front?" without counting full-screen videos, browsers or slideshows: exclusive Direct3D full screen
/// counts, and any other full-screen window (Windows' busy state, or a borderless window covering its whole monitor, which Windows often
/// does not report) counts only when its program is a game: Windows' Game Bar has marked it (GameConfigStore), or it sits in a game
/// store's library folder (Game Bar misses many, CS2 among them).
public sealed class GameInFront
{
    private const string GamesKey = @"System\GameConfigStore\Children";
    private const int QueryLimited = 0x1000;

    // Folders the game stores install games into; a program under one of them is a game.
    private static readonly string[] LibraryFolders =
    {
        @"\steamapps\common\", @"\Epic Games\", @"\GOG Galaxy\Games\", @"\GOG Games\", @"\Ubisoft Game Launcher\games\",
        @"\EA Games\", @"\Riot Games\", @"\XboxGames\", @"\Amazon Games\Library\", @"\Battle.net\Games\",
    };

    [DllImport("kernel32.dll")] private static extern IntPtr OpenProcess(int access, bool inherit, uint pid);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern bool QueryFullProcessImageName(IntPtr process, int flags, StringBuilder text, ref int length);
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    [DllImport("user32.dll")] private static extern IntPtr GetShellWindow();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr window, StringBuilder name, int max);

    [StructLayout(LayoutKind.Sequential)] private struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] private struct MonitorInfo { public int Size; public Rect Monitor, Work; public uint Flags; }

    private const uint DefaultToNull = 0;

    private readonly object _gate = new();
    private HashSet<string>? _games;
    private long _readAt;
    private bool _reading;
    private uint _lastPid;
    private bool _lastAnswer;

    /// True when a full-screen game is in front. Cheap enough for each pop-up: the list of games is read on a worker and renewed every
    /// <see cref="CoreTiming.GameListRefreshMs"/>; until the first read, the library folders alone decide.
    public bool Now()
    {
        var state = FullScreenWatcher.State();
        if (state == FullScreenWatcher.RunningD3DFullScreen) return true;
        var window = GetForegroundWindow();
        if (state != FullScreenWatcher.Busy && !CoversMonitor(window)) return false;
        GetWindowThreadProcessId(window, out var pid);
        if (pid == 0) return false;
        var games = Games(); // null until its first read: the library folders still count
        lock (_gate)
        {
            if (pid == _lastPid && games is not null) return _lastAnswer;
            _lastAnswer = PathOf(pid) is { Length: > 0 } path && (games?.Contains(path) == true || InLibrary(path));
            _lastPid = pid;
            return _lastAnswer;
        }
    }

    // The games' paths, renewed off the calling thread when old; null until the first read finishes.
    private HashSet<string>? Games()
    {
        lock (_gate)
        {
            if (!_reading && (_games is null || Environment.TickCount64 - _readAt > CoreTiming.GameListRefreshMs))
            {
                _reading = true;
                Task.Run(Read);
            }
            return _games;
        }
    }

    private void Read()
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var children = Registry.CurrentUser.OpenSubKey(GamesKey);
            foreach (var name in children?.GetSubKeyNames() ?? Array.Empty<string>())
            {
                using var child = children!.OpenSubKey(name);
                if (child?.GetValue("MatchedExeFullPath") is string path && path.Length > 0) found.Add(path);
            }
        }
        catch (Exception e) when (e is System.Security.SecurityException or IOException or UnauthorizedAccessException)
        {
            Trace.WriteLine($"GameInFront: could not read Windows' game list: {e.Message}");
        }
        lock (_gate)
        {
            (_games, _readAt, _reading, _lastPid) = (found, Environment.TickCount64, false, 0);
        }
    }

    private static bool InLibrary(string path) => LibraryFolders.Any(f => path.Contains(f, StringComparison.OrdinalIgnoreCase));

    // A borderless full-screen window: it covers its whole monitor (taskbar too). The desktop is not one.
    private static bool CoversMonitor(IntPtr window)
    {
        if (window == IntPtr.Zero || window == GetShellWindow() || !GetWindowRect(window, out var rect)) return false;
        var monitor = MonitorFromWindow(window, DefaultToNull);
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (monitor == IntPtr.Zero || !GetMonitorInfo(monitor, ref info)) return false;
        var name = new StringBuilder(32);
        if (GetClassName(window, name, name.Capacity) > 0 && name.ToString() is "Progman" or "WorkerW") return false;
        var m = info.Monitor;
        return rect.Left <= m.Left && rect.Top <= m.Top && rect.Right >= m.Right && rect.Bottom >= m.Bottom;
    }

    private static string PathOf(uint pid)
    {
        var process = OpenProcess(QueryLimited, false, pid);
        if (process == IntPtr.Zero) return string.Empty;
        try
        {
            var text = new StringBuilder(1024);
            var length = text.Capacity;
            return QueryFullProcessImageName(process, 0, text, ref length) ? text.ToString() : string.Empty;
        }
        finally { CloseHandle(process); }
    }
}
