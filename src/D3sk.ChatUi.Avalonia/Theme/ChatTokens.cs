using Avalonia.Media;
using D3sk.ChatUi.Spec;

namespace D3sk.ChatUi.Avalonia.Theme;

/// <summary>The palette-independent colours of the shared spec: actions (accent, ok, danger…) and each brand's mark.</summary>
public static class ChatTokens
{
    /// <summary>An action colour by its spec name (accent, danger, warning, ok, codeText, errorText, diffAddBg…), as the applied palette has it.</summary>
    public static Color Action(string name) => ChatPalettes.Active.Action(name);

    /// <summary>The colour of a brand's working mark (claude, openai, grok…) in the applied palette; d3skhand's for an unknown one.</summary>
    public static Color Brand(string? brand) => ChatPalettes.Active.Brand(brand);

    /// <summary>An action colour of the shared spec, whatever the palette (see <see cref="ChatPalette.Action"/>).</summary>
    internal static Color SharedAction(string name) => Css(ChatSpec.Tokens["actions"]![name]!.GetValue<string>());

    /// <summary>A spec colour: CSS hex, so an 8-digit one is <c>#RRGGBBAA</c> (Avalonia's own parser reads <c>#AARRGGBB</c>).</summary>
    internal static Color Css(string hex) =>
        hex.Length == 9 && hex[0] == '#'
            ? Color.FromArgb(Convert.ToByte(hex[7..9], 16), Convert.ToByte(hex[1..3], 16), Convert.ToByte(hex[3..5], 16), Convert.ToByte(hex[5..7], 16))
            : Color.Parse(hex);

    internal static bool IsSharedBrand(string? brand) => brand is not null && ChatSpec.Tokens["brands"]![brand] is not null;

    /// <summary>A brand colour of the shared spec, whatever the palette.</summary>
    internal static Color SharedBrand(string? brand) =>
        Css((ChatSpec.Tokens["brands"]![brand ?? ""] ?? ChatSpec.Tokens["brands"]!["d3skhand"])!.GetValue<string>());

    /// <summary>A radius by its spec name (box, user, tool, badge).</summary>
    public static double Radius(string name) => ChatSpec.Tokens["radius"]![name]!.GetValue<double>();

    /// <summary>A spacing by its spec name (messageGap, railIndent, partGap, columnMax).</summary>
    public static double Spacing(string name) => ChatSpec.Tokens["spacing"]![name]!.GetValue<double>();

    /// <summary>The action colours of a palette as resource keys (<c>Chat.Accent</c>, <c>Chat.Danger</c>…).</summary>
    public static IReadOnlyDictionary<string, Color> ActionsOf(ChatPalette palette) =>
        ChatSpec.Tokens["actions"]!.AsObject().ToDictionary(p => "Chat." + char.ToUpperInvariant(p.Key[0]) + p.Key[1..], p => palette.Action(p.Key));
}
