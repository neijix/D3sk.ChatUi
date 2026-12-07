using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using D3sk.ChatUi.Avalonia.Theme;

namespace D3sk.ChatUi.Avalonia.Tests.Theme;

public class ChatThemeTests
{
    public static TheoryData<string> Ids()
    {
        var data = new TheoryData<string>();
        foreach (var p in ChatPalettes.All) data.Add(p.Id);
        return data;
    }

    [Fact]
    [Trait("Preserve", "P46")]
    public void The_six_palettes_of_the_web_desk_are_kept_and_a_light_one_follows()
    {
        Assert.Equal(["teal", "slate", "midnight", "ocean", "forest", "dusk", "light"], ChatPalettes.All.Select(p => p.Id));
        Assert.Equal(["light"], ChatPalettes.All.Where(p => p.IsLight).Select(p => p.Id));
        var teal = ChatPalettes.Get("teal");
        Assert.Equal(Color.Parse("#13242d"), teal.Bg);
        Assert.Equal(Color.Parse("#869aa4"), teal.Muted);
        Assert.Equal(Color.Parse("#96887f"), ChatPalettes.Get("dusk").Muted);
    }

    [Fact]
    public void An_unknown_id_falls_back_to_teal()
    {
        Assert.Equal("teal", ChatPalettes.Get("nope").Id);
        Assert.Equal("teal", ChatPalettes.Get(null).Id);
    }

    [Theory]
    [MemberData(nameof(Ids))]
    [Trait("Accessibility", "B26")]
    public void Every_text_colour_reaches_4_5_to_1_on_every_background(string id)
    {
        var p = ChatPalettes.Get(id);
        foreach (var fg in p.Foregrounds)
            foreach (var bg in p.Backgrounds)
                Assert.True(Contrast.Ratio(fg, bg) >= Contrast.MinimumRatio,
                    $"{id}: {fg} on {bg} = {Contrast.Ratio(fg, bg):F2}");
    }

    [Theory]
    [MemberData(nameof(Ids))]
    [Trait("Accessibility", "B26")]
    public void Action_texts_reach_4_5_to_1_on_the_backgrounds_they_sit_on(string id)
    {
        var p = ChatPalettes.Get(id);
        foreach (var name in new[] { "codeText", "errorText" })
            foreach (var bg in p.Backgrounds)
                Assert.True(Contrast.Ratio(p.Action(name), bg) >= Contrast.MinimumRatio, $"{id}: {name} on {bg} = {Contrast.Ratio(p.Action(name), bg):F2}");
        foreach (var (text, fill) in new[] { ("diffAddText", "diffAddBg"), ("diffDelText", "diffDelBg") })
            foreach (var bg in p.Backgrounds)
            {
                var ground = Over(p.Action(fill), bg);
                Assert.True(Contrast.Ratio(p.Action(text), ground) >= Contrast.MinimumRatio, $"{id}: {text} on {fill} over {bg} = {Contrast.Ratio(p.Action(text), ground):F2}");
            }
    }

    [Fact]
    [Trait("Accessibility", "B26")]
    public void The_light_palette_keeps_its_status_colours_readable_on_white_and_the_panel()
    {
        var p = ChatPalettes.Get("light");
        foreach (var name in new[] { "accent", "danger", "warning", "ok" })
            foreach (var bg in new[] { p.Bg, p.Panel, p.Panel2 })
                Assert.True(Contrast.Ratio(p.Action(name), bg) >= Contrast.MinimumRatio, $"{name} on {bg}");
        Assert.True(Contrast.Ratio(Colors.White, p.Action("accent")) >= Contrast.MinimumRatio, "white on the accent button");
        Assert.True(Contrast.Ratio(Colors.White, p.Action("danger")) >= Contrast.MinimumRatio, "white on the danger button");
    }

    [Fact]
    public void The_light_palette_merges_its_colours_over_the_shared_ones()
    {
        var light = ChatPalettes.Get("light");
        Assert.Equal(Color.Parse("#2b6cb0"), light.Action("accent"));
        Assert.Equal(Color.Parse("#1f2328"), light.Brand("grok"));
        Assert.Equal(Color.Parse("#e8edf0"), ChatPalettes.Get("teal").Brand("grok"));
        Assert.Equal(Color.Parse("#d9b97c"), ChatPalettes.Get("slate").Action("codeText"));
        Assert.Equal(light.Brand("d3skhand"), light.Brand("unknown"));
    }

    [Fact]
    public void An_eight_digit_spec_colour_is_css_rrggbbaa()
    {
        Assert.Equal(Color.FromArgb(0x24, 0x3f, 0xb9, 0x50), ChatPalettes.Get("teal").Action("diffAddBg"));
        Assert.Equal(Color.FromArgb(0x22, 0xc6, 0x28, 0x28), ChatPalettes.Get("light").Action("diffDelBg"));
    }

    private static Color Over(Color top, Color under)
    {
        var a = top.A / 255.0;
        byte Mix(byte t, byte u) => (byte)Math.Round(t * a + u * (1 - a));
        return Color.FromRgb(Mix(top.R, under.R), Mix(top.G, under.G), Mix(top.B, under.B));
    }

    [Fact]
    public void Contrast_matches_the_wcag_extremes()
    {
        Assert.Equal(21, Contrast.Ratio(Colors.Black, Colors.White), 3);
        Assert.Equal(1, Contrast.Ratio(Colors.Gray, Colors.Gray), 3);
    }

    [Fact]
    [Trait("Accessibility", "B26")]
    public void No_text_size_is_under_13()
    {
        Assert.All(ChatTypography.Sizes.Values, s => Assert.True(s >= 13));
        Assert.True(ChatTypography.MinimumSize >= 13);
    }

    [Fact]
    [Trait("Accessibility", "B26")]
    public void The_focus_ring_is_visible_on_every_background()
    {
        foreach (var p in ChatPalettes.All)
            foreach (var bg in p.Backgrounds)
                Assert.True(Contrast.Ratio(p.Action("accent"), bg) >= 3.0, $"{p.Id} {bg}");
        Assert.True(ChatFocus.Thickness >= 2);
    }

    [AvaloniaFact]
    [Trait("Accessibility", "B26")]
    public void Focus_styles_set_a_ring_for_keyboard_focus()
    {
        var styles = ChatFocus.CreateStyles();
        Assert.NotEmpty(styles);
        Assert.All(styles.OfType<Style>(), s =>
            Assert.Contains(s.Setters.OfType<Setter>(), x => x.Property == global::Avalonia.Controls.Primitives.TemplatedControl.BorderThicknessProperty));
    }

    [AvaloniaFact]
    public void Apply_puts_brushes_and_sizes_in_the_resources_and_switches()
    {
        var res = new ResourceDictionary();
        ChatTheme.Apply(res, "slate");
        Assert.Equal(Color.Parse("#1e1e1e"), ((SolidColorBrush)res["Chat.Bg"]!).Color);
        Assert.Equal(14.0, res["Chat.FontSize.Body"]);
        ChatTheme.Apply(res, "dusk");
        Assert.Equal(Color.Parse("#1c1614"), ((SolidColorBrush)res["Chat.Bg"]!).Color);
        ChatTheme.Apply(res, "light");
        Assert.Equal(Color.Parse("#ffffff"), ((SolidColorBrush)res["Chat.Bg"]!).Color);
        Assert.Equal(Color.Parse("#7a4e00"), ((SolidColorBrush)res["Chat.CodeText"]!).Color);
        Assert.Equal(true, res["Chat.IsLight"]);
        Assert.Equal(Color.Parse("#2b6cb0"), ChatTokens.Action("accent"));
        ChatTheme.Apply(res, "teal");
        Assert.Equal(Color.Parse("#4a9df8"), ChatTokens.Action("accent"));
    }
}
