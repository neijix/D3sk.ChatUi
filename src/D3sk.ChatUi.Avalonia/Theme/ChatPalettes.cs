using System.Text.Json.Nodes;
using Avalonia.Media;
using D3sk.ChatUi.Spec;

namespace D3sk.ChatUi.Avalonia.Theme;

/// <summary>The palettes of the shared spec (<c>spec/chat-ui.json</c> tokens.palettes: six dark, one light), the web chat's too.</summary>
public static class ChatPalettes
{
    /// <summary>The palette used when none is chosen.</summary>
    public static string DefaultId { get; } = ChatSpec.Tokens["palettes"]!["default"]!.GetValue<string>();

    /// <summary>All palettes, in the order Settings lists them.</summary>
    public static IReadOnlyList<ChatPalette> All { get; } = Load();

    /// <summary>The palette <see cref="ChatTheme.Apply"/> applied last (the default before any): <see cref="ChatTokens"/> reads its overrides.</summary>
    public static ChatPalette Active { get; internal set; } = All.First(p => p.Id == DefaultId);

    /// <summary>The palette for an id; an unknown or empty id gives the default (teal).</summary>
    public static ChatPalette Get(string? id) =>
        All.FirstOrDefault(p => p.Id == id) ?? All.First(p => p.Id == DefaultId);

    private static Dictionary<string, Color> Colors(JsonNode? node) =>
        node?.AsObject().ToDictionary(e => e.Key, e => ChatTokens.Css(e.Value!.GetValue<string>())) ?? [];

    private static ChatPalette[] Load()
    {
        var palettes = ChatSpec.Tokens["palettes"]!;
        return ChatSpec.Strings(palettes["order"]).Select(id =>
        {
            var p = palettes["values"]![id]!;
            Color C(string name) => ChatTokens.Css(p[name]!.GetValue<string>());
            return new ChatPalette(id, C("bg"), C("panel"), C("panel2"), C("border"), C("text"), C("strong"), C("muted"),
                C("userBg"), C("userBorder"), C("codeBg"), C("rail"),
                p["scheme"]?.GetValue<string>() == "light", Colors(p["actions"]), Colors(p["brands"]));
        }).ToArray();
    }
}
