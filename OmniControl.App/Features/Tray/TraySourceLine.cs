using OmniControl.App.Features.States;

namespace OmniControl.App.Features.Tray;

/// The words of a slider row's source line: which way its level goes ("Monitor brightness"; "Digital dimming · monitor doesn't accept
/// brightness"; "Monitor brightness on 1 · digital on 1"), and its tooltip. Pure, no UI.
public static class TraySourceLine
{
    /// The ways in use, the preferred kind first (one without a <see cref="LevelSource.Why"/>), one group per kind.
    public static IReadOnlyList<IGrouping<string, LevelSource>> Kinds(IEnumerable<LevelSource> sources) =>
        sources.GroupBy(s => s.Tag).OrderBy(k => k.First().Why is not null).ToList();

    public static string Text(IEnumerable<LevelSource> sources)
    {
        var kinds = Kinds(sources);
        if (kinds.Count == 0) return string.Empty;
        if (kinds.Count == 1) return kinds[0].First() is { Why: { } why } one ? $"{one.Line} · {why}" : kinds[0].First().Line;
        return string.Join(" · ", kinds.Select((k, i) => $"{(i == 0 ? k.First().Line : k.Key.ToLowerInvariant())} on {k.Count()}"));
    }

    public static string Tip(IEnumerable<LevelSource> sources) => string.Join(Environment.NewLine, Kinds(sources).Select(k => k.First().Tip));
}
