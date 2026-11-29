using OmniControl.App.Features.Hotkeys;
using OmniControl.Core.Engine.Keyboard;

namespace OmniControl.App.Features.Volume;

/// The keyboard's Volume up and down keys (and volume knobs) stepping the master by OmniControl's step instead of Windows' 2: owns the
/// switch and the step, and holds the key hook only while the switch is on. Mute stays with Windows.
public sealed class VolumeKeys : IDisposable
{
    public const int MinStep = 1, MaxStep = 25;

    /// The words the switch, its action and the page's search entry are found by.
    public const string Keywords = "volume keys keyboard knob media keys step change by per press windows 2 louder quieter";

    private const string HookRefused = "Windows didn't let OmniControl take the volume keys.";
    private const string NotElevated = "Keys pressed while an administrator window is in front still change by 2.";

    private readonly ISettingSlot<bool> _on;
    private readonly ISettingSlot<int> _step;
    private readonly Action<LevelMove> _stepMaster;
    private readonly VolumeKeyHook _hook = new();

    /// <param name="stepMaster">Steps the master as a Volume up or down action does (with the volume pop-up).</param>
    public VolumeKeys(ISettingSlot<bool> on, ISettingSlot<int> step, Action<LevelMove> stepMaster)
    {
        (_on, _step, _stepMaster) = (on, step, stepMaster);
        _hook.Pressed += OnPressed;
        Follow();
    }

    public bool IsOn => _on.Value;

    public int Step => Math.Clamp(_step.Value, MinStep, MaxStep);

    /// What the Volume keys group's thin line says, or null: the hook was refused, or Windows keeps administrator windows' keys from it.
    public string? Status { get; private set; }

    /// The switch, the step or the status changed (on the UI thread).
    public event Action? Changed;

    public void SetOn(bool on)
    {
        if (_on.Value == on) return;
        _on.Value = on;
        Follow();
    }

    public void SetStep(int step)
    {
        _step.Value = Math.Clamp(step, MinStep, MaxStep);
        Changed?.Invoke();
    }

    /// Puts the switch's toggle action in the master list.
    public void Register(IActionRegistry actions, string category) =>
        actions.Register(new HotkeyAction("volume.keys.own", "Toggle volume keys step", category, Keywords,
            _ => Dispatcher.UIThread.Post(() => Guard.Run("Volume keys: toggle", () => SetOn(!IsOn)))));

    private void Follow()
    {
        if (IsOn) Status = !_hook.Start() ? HookRefused : AdministratorMode.IsElevated ? null : NotElevated;
        else
        {
            _hook.Stop();
            Status = null;
        }
        Changed?.Invoke();
    }

    private void OnPressed(int direction) => Guard.Run("Volume keys: step", () => _stepMaster(new LevelMove(direction * Step)));

    public void Dispose()
    {
        _hook.Pressed -= OnPressed;
        _hook.Dispose();
    }
}
