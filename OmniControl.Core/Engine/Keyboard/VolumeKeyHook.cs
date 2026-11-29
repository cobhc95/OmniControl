using OmniControl.Core.Engine.Mouse;

namespace OmniControl.Core.Engine.Keyboard;

/// Takes the Volume up and Volume down keys (keyboards, knobs) from Windows: a low-level keyboard hook on its own message-loop thread that
/// swallows their presses, repeats and releases and raises <see cref="Pressed"/> once per press or repeat. Mute is left to Windows, and so
/// are keys OmniControl sent itself. The callback only classifies; the answer is raised on the pool.
public sealed class VolumeKeyHook : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const uint WmKeyDown = 0x100, WmSysKeyDown = 0x104, WmQuit = 0x12;
    private const uint VkVolumeDown = 0xAE, VkVolumeUp = 0xAF;

    [StructLayout(LayoutKind.Sequential)]
    private struct HookData { public uint Vk, Scan, Flags, Time; public UIntPtr ExtraInfo; }

    [StructLayout(LayoutKind.Sequential)]
    private struct Msg { public IntPtr Hwnd; public uint Message; public UIntPtr WParam; public IntPtr LParam; public uint Time; public int X, Y; }

    private delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr SetWindowsHookEx(int id, HookProc proc, IntPtr module, uint thread);
    [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] private static extern int GetMessage(out Msg m, IntPtr h, uint min, uint max);
    [DllImport("user32.dll")] private static extern bool PostThreadMessage(uint thread, uint msg, UIntPtr w, IntPtr l);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandle(string? name);

    private uint _thread;

    /// Raised on a pool thread for each press or repeat: +1 for Volume up, -1 for Volume down.
    public event Action<int>? Pressed;

    public bool Running => _thread != 0;

    /// Installs the hook; false when Windows refuses it. Does nothing when it is already running.
    public bool Start()
    {
        if (_thread != 0) return true;
        var ready = new ManualResetEventSlim();
        var installed = false;
        new Thread(() => Loop(ready, ok => installed = ok)) { IsBackground = true, Name = "Volume key hook", Priority = ThreadPriority.Highest }.Start();
        ready.Wait();
        return installed;
    }

    /// Removes the hook; the keys then reach Windows as usual.
    public void Stop()
    {
        var thread = _thread;
        _thread = 0;
        if (thread != 0) PostThreadMessage(thread, WmQuit, UIntPtr.Zero, IntPtr.Zero);
    }

    public void Dispose() => Stop();

    private void Loop(ManualResetEventSlim ready, Action<bool> report)
    {
        var thread = GetCurrentThreadId();
        HookProc proc = Filter;
        var hook = SetWindowsHookEx(WhKeyboardLl, proc, GetModuleHandle(null), 0);
        if (hook != IntPtr.Zero) _thread = thread;
        report(hook != IntPtr.Zero);
        ready.Set();
        if (hook == IntPtr.Zero) return;
        try
        {
            while (GetMessage(out _, IntPtr.Zero, 0, 0) > 0) { }
        }
        finally
        {
            UnhookWindowsHookEx(hook);
            GC.KeepAlive(proc); // the callback must outlive the hook
        }
    }

    private IntPtr Filter(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var data = Marshal.PtrToStructure<HookData>(lParam);
            if (data.Vk is VkVolumeUp or VkVolumeDown && data.ExtraInfo != InputSender.Marker)
            {
                if ((uint)wParam is WmKeyDown or WmSysKeyDown)
                {
                    var direction = data.Vk == VkVolumeUp ? 1 : -1;
                    ThreadPool.QueueUserWorkItem(_ => Pressed?.Invoke(direction));
                }
                return (IntPtr)1;
            }
        }
        return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
    }
}
