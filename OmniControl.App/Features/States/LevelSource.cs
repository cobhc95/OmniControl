namespace OmniControl.App.Features.States;

/// One of the ways a level reaches the same thing (a display's brightness: the monitor's own, or digital dimming). Its owner says whether
/// it is the way in use now; a row holding several moves only those in use and says which way each goes.
/// <param name="Of">What it reaches (a display's Windows name): the ways of one thing share it; null while not known.</param>
/// <param name="Tag">The one word a menu tags it with ("Monitor", "Digital").</param>
/// <param name="Line">What the row's source line calls it ("Monitor brightness").</param>
/// <param name="Tip">What the source line's tooltip says about it.</param>
/// <param name="Icon">The library icon a row shows while this way is in use.</param>
/// <param name="Why">Why this way is in use, said after <paramref name="Line"/> ("monitor doesn't accept brightness"); null for the preferred way.</param>
public sealed record LevelSource(Func<string?> Of, Func<bool> InUse, string Tag, string Line, string Tip, string Icon, string? Why = null)
{
    /// True for a state that is the only way to its level or the way in use now.
    public static bool Active(StateEntry state) => state.Source?.InUse() ?? true;
}
