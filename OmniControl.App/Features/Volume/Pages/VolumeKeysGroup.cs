namespace OmniControl.App.Features.Volume.Pages;

/// The Mixer tab's Volume keys group: the switch that lets OmniControl step the volume keys, the step beside it (dimmed while off), the summary
/// on the header and one thin line when Windows keeps some keys from it.
public sealed partial class VolumeKeysGroup : ObservableObject, IDisposable
{
    private readonly VolumeKeys _keys;

    public const string SwitchLabel = "Use OmniControl's step", StepLabel = "Change by";

    public const string SwitchTip = "Volume up and down keys and knobs change the volume by OmniControl's step instead of Windows' 2, with OmniControl's volume pop-up. Mute is left to Windows.";

    public CardGroup Group { get; } = new("Volume/Keys", "Volume keys", string.Empty) { ExpandedByDefault = true, Tip = SwitchTip };

    public ObservableCollection<object> Items { get; } = new();

    public ToggleItem Switch { get; }

    public SliderItem Step { get; }

    /// The thin line under the cards; null: none.
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasStatus))] private string? _status;

    public bool HasStatus => Status is not null;

    public VolumeKeysGroup(VolumeKeys keys, Action<string> report)
    {
        _keys = keys;
        Switch = new ToggleItem(SwitchLabel, keys.IsOn, keys.SetOn) { Half = true, Tip = SwitchTip };
        Step = new SliderItem(StepLabel, keys.Step, Apply, report, VolumeKeys.MinStep, VolumeKeys.MaxStep, " %", Hotkeys.HotkeyAction.DefaultStep) { Half = true };
        Items.Add(Switch);
        Items.Add(Step);
        keys.Changed += Sync;
        Sync();
    }

    private OperationResult Apply(int step)
    {
        _keys.SetStep(step);
        return OperationResult.Ok();
    }

    private void Sync()
    {
        Switch.Load(_keys.IsOn);
        Step.Load(_keys.Step);
        if (_keys.IsOn) Step.Availability.MakeAvailable();
        else Step.Availability.MakeUnavailable("Turn on Use OmniControl's step first.");
        Status = _keys.Status;
        Group.Summary = _keys.IsOn ? $"OmniControl · {_keys.Step} % per press" : "Windows · 2 % per press";
    }

    public void Dispose() => _keys.Changed -= Sync;
}
