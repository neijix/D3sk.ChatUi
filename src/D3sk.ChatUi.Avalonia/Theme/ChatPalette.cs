using Avalonia.Media;

namespace D3sk.ChatUi.Avalonia.Theme;

/// <summary>
/// One colour theme: the chrome tokens of the web desk's <c>html[data-theme]</c> blocks, its scheme and the
/// action and brand colours it replaces (a palette's own <c>actions</c> / <c>brands</c> in the spec).
/// </summary>
public sealed record ChatPalette(
    string Id,
    Color Bg,
    Color Panel,
    Color Panel2,
    Color Border,
    Color Text,
    Color Strong,
    Color Muted,
    Color UserBg,
    Color UserBorder,
    Color CodeBg,
    Color Rail,
    bool IsLight = false,
    IReadOnlyDictionary<string, Color>? ActionOverrides = null,
    IReadOnlyDictionary<string, Color>? BrandOverrides = null)
{
    /// <summary>Every colour a text can sit on.</summary>
    public IReadOnlyList<Color> Backgrounds => [Bg, Panel, Panel2, UserBg, CodeBg];

    /// <summary>Every text colour.</summary>
    public IReadOnlyList<Color> Foregrounds => [Text, Strong, Muted];

    /// <summary>An action colour by its spec name: the palette's own, else the shared one.</summary>
    public Color Action(string name) =>
        ActionOverrides is not null && ActionOverrides.TryGetValue(name, out var own) ? own : ChatTokens.SharedAction(name);

    /// <summary>A brand's mark colour: the palette's own, else the shared one (d3skhand's for an unknown brand).</summary>
    public Color Brand(string? brand)
    {
        if (BrandOverrides is not null)
        {
            if (brand is not null && BrandOverrides.TryGetValue(brand, out var own)) return own;
            if (ChatTokens.IsSharedBrand(brand)) return ChatTokens.SharedBrand(brand);
            if (BrandOverrides.TryGetValue("d3skhand", out var fallback)) return fallback;
        }
        return ChatTokens.SharedBrand(brand);
    }
}
