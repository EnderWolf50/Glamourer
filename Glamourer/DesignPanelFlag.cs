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
        => flag switch
        {
            DesignPanelFlag.Customization          => Loc.U8("Customization"),
            DesignPanelFlag.Equipment              => Loc.U8("Equipment"),
            DesignPanelFlag.AdvancedCustomizations => Loc.U8("Advanced Customization"),
            DesignPanelFlag.AdvancedDyes           => Loc.U8("Advanced Dyes"),
            DesignPanelFlag.DesignDetails          => Loc.U8("Design Details"),
            DesignPanelFlag.ApplicationRules       => Loc.U8("Application Rules"),
            DesignPanelFlag.ModAssociations        => Loc.U8("Mod Associations"),
            DesignPanelFlag.DesignLinks            => Loc.U8("Design Links"),
            DesignPanelFlag.DebugData              => Loc.U8("Debug Data"),
            DesignPanelFlag.AppearanceDetails      => Loc.U8("Appearance Details"),
            _                                      => ""u8,
        };

    public static CollapsingHeader Header(this DesignPanelFlag flag, Configuration config)
    {
        if (config.HideDesignPanel.HasFlag(flag))
            return new CollapsingHeader()
            {
                Disposed = true,
            };

        var expand = config.AutoExpandDesignPanel.HasFlag(flag);
        var label  = string.Concat(System.Text.Encoding.UTF8.GetString(flag.ToName()), "###", flag.ToString());
        return ImUtf8.CollapsingHeaderId(label, expand ? ImGuiTreeNodeFlags.DefaultOpen : ImGuiTreeNodeFlags.None);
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
