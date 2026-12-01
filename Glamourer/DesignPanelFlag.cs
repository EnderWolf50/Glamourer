using Glamourer.Designs;
using Dalamud.Bindings.ImGui;
using OtterGui.Text;
using OtterGui.Text.EndObjects;

namespace Glamourer;

[Flags]
public enum DesignPanelFlag : uint
{
    Customization          = 0x0001,
    Equipment              = 0x0002,
    AdvancedCustomizations = 0x0004,
    AdvancedDyes           = 0x0008,
    AppearanceDetails      = 0x0010,
    DesignDetails          = 0x0020,
    ModAssociations        = 0x0040,
    DesignLinks            = 0x0080,
    ApplicationRules       = 0x0100,
    DebugData              = 0x0200,
}

public static class DesignPanelFlagExtensions
{
    public static ReadOnlySpan<byte> ToName(this DesignPanelFlag flag)
        => Loc.U8(flag.ToEnglishName());

    private static string ToEnglishName(this DesignPanelFlag flag)
        => flag switch
        {
            DesignPanelFlag.Customization          => "Customization",
            DesignPanelFlag.Equipment              => "Equipment",
            DesignPanelFlag.AdvancedCustomizations => "Advanced Customization",
            DesignPanelFlag.AdvancedDyes           => "Advanced Dyes",
            DesignPanelFlag.DesignDetails          => "Design Details",
            DesignPanelFlag.ApplicationRules       => "Application Rules",
            DesignPanelFlag.ModAssociations        => "Mod Associations",
            DesignPanelFlag.DesignLinks            => "Design Links",
            DesignPanelFlag.DebugData              => "Debug Data",
            DesignPanelFlag.AppearanceDetails      => "Appearance Details",
            _                                      => string.Empty,
        };

    public static CollapsingHeader Header(this DesignPanelFlag flag, Configuration config)
    {
        if (config.HideDesignPanel.HasFlag(flag))
            return new CollapsingHeader()
            {
                Disposed = true,
            };

        var expand = config.AutoExpandDesignPanel.HasFlag(flag);
        return ImUtf8.CollapsingHeaderId(Loc.U8Label(flag.ToEnglishName()), expand ? ImGuiTreeNodeFlags.DefaultOpen : ImGuiTreeNodeFlags.None);
    }

    public static void DrawTable(ReadOnlySpan<byte> label, DesignPanelFlag hidden, DesignPanelFlag expanded, Action<DesignPanelFlag> setterHide,
        Action<DesignPanelFlag> setterExpand)
    {
        var checkBoxWidth = Math.Max(ImGui.GetFrameHeight(), ImUtf8.CalcTextSize(Loc.T("Expand")).X);
        var textWidth     = Enum.GetValues<DesignPanelFlag>().Max(p => ImUtf8.CalcTextSize(p.ToName()).X);
        var       tableSize     = 2 * (textWidth + 2 * checkBoxWidth) + 10 * ImGui.GetStyle().CellPadding.X + 2 * ImGui.GetStyle().WindowPadding.X + 2 * ImGui.GetStyle().FrameBorderSize;
        using var table         = ImUtf8.Table(label, 6, ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders, new Vector2(tableSize, 6 * ImGui.GetFrameHeight()));
        if (!table)
            return;

        var headerColor    = ImGui.GetColorU32(ImGuiCol.TableHeaderBg);
        var checkBoxOffset = (checkBoxWidth - ImGui.GetFrameHeight()) / 2;
        ImUtf8.TableSetupColumn(Loc.T("Panel##1"),  ImGuiTableColumnFlags.WidthFixed, textWidth);
        ImUtf8.TableSetupColumn(Loc.T("Show##1"),   ImGuiTableColumnFlags.WidthFixed, checkBoxWidth);
        ImUtf8.TableSetupColumn(Loc.T("Expand##1"), ImGuiTableColumnFlags.WidthFixed, checkBoxWidth);
        ImUtf8.TableSetupColumn(Loc.T("Panel##2"),  ImGuiTableColumnFlags.WidthFixed, textWidth);                                  
        ImUtf8.TableSetupColumn(Loc.T("Show##2"),   ImGuiTableColumnFlags.WidthFixed, checkBoxWidth);
        ImUtf8.TableSetupColumn(Loc.T("Expand##2"), ImGuiTableColumnFlags.WidthFixed, checkBoxWidth);

        ImGui.TableHeadersRow();
        foreach (var panel in Enum.GetValues<DesignPanelFlag>())
        {
            using var id = ImUtf8.PushId((int)panel);
            ImGui.TableNextColumn();
            ImGui.TableSetBgColor(ImGuiTableBgTarget.CellBg, headerColor);
            ImUtf8.TextFrameAligned(panel.ToName());
            var isShown    = !hidden.HasFlag(panel);
            var isExpanded = expanded.HasFlag(panel);

            ImGui.TableNextColumn();
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + checkBoxOffset);
            if (ImUtf8.Checkbox("##show"u8, ref isShown))
                setterHide.Invoke(isShown ? hidden & ~panel : hidden | panel);
            ImUtf8.HoverTooltip(
                Loc.T("Show this panel and associated functionality in all relevant tabs.\n\nToggling this off does NOT disable any functionality, just the display of it, so hide panels at your own risk."));

            ImGui.TableNextColumn();
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + checkBoxOffset);
            if (ImUtf8.Checkbox("##expand"u8, ref isExpanded))
                setterExpand.Invoke(isExpanded ? expanded | panel : expanded & ~panel);
            ImUtf8.HoverTooltip(Loc.T("Expand this panel by default in all relevant tabs."));
        }
    }
}
