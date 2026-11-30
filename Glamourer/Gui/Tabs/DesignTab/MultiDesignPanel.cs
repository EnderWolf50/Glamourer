using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Glamourer.Designs;
using Glamourer.Interop.Material;
using Dalamud.Bindings.ImGui;
using OtterGui.Extensions;
using OtterGui.Raii;
using OtterGui.Text;
using static Glamourer.Gui.Tabs.HeaderDrawer;

namespace Glamourer.Gui.Tabs.DesignTab;

public class MultiDesignPanel(
    DesignFileSystemSelector selector,
    DesignManager editor,
    DesignColors colors,
    Configuration config)
{
    private readonly Button[] _leftButtons  = [];
    private readonly Button[] _rightButtons = [new IncognitoButton(config)];

    private readonly DesignColorCombo _colorCombo = new(colors, true);

    public void Draw()
    {
        if (selector.SelectedPaths.Count == 0)
            return;

        HeaderDrawer.Draw(string.Empty, 0, ImGui.GetColorU32(ImGuiCol.FrameBg), _leftButtons, _rightButtons);
        using var child = ImUtf8.Child("##MultiPanel"u8, default, true);
        if (!child)
            return;

        var width       = ImGuiHelpers.ScaledVector2(145, 0);
        var treeNodePos = ImGui.GetCursorPos();
        _numDesigns = DrawDesignList();
        DrawCounts(treeNodePos);
        var offset = DrawMultiTagger(width);
        DrawMultiColor(width, offset);
        DrawMultiQuickDesignBar(offset);
        DrawMultiLock(offset);
        DrawMultiResetSettings(offset);
        DrawMultiResetDyes(offset);
        DrawMultiForceRedraw(offset);
        DrawAdvancedButtons(offset);
        DrawApplicationButtons(offset);
    }

    private void DrawCounts(Vector2 treeNodePos)
    {
        var startPos   = ImGui.GetCursorPos();
        var numFolders = selector.SelectedPaths.Count - _numDesigns;
        var text = (_numDesigns, numFolders) switch
        {
            (0, 0)   => string.Empty, // should not happen
            (> 0, 0) => Loc.F("{0} Designs", _numDesigns),
            (0, > 0) => Loc.F("{0} Folders", numFolders),
            _        => Loc.F("{0} Designs, {1} Folders", _numDesigns, numFolders),
        };
        ImGui.SetCursorPos(treeNodePos);
        ImUtf8.TextRightAligned(text);
        ImGui.SetCursorPos(startPos);
    }

    private void ResetCounts()
    {
        _numQuickDesignEnabled      = 0;
        _numDesignsLocked           = 0;
        _numDesignsForcedRedraw     = 0;
        _numDesignsResetSettings    = 0;
        _numDesignsResetDyes        = 0;
        _numDesignsWithAdvancedDyes = 0;
        _numAdvancedDyes            = 0;
    }

    private bool CountLeaves(DesignFileSystem.IPath path)
    {
        if (path is not DesignFileSystem.Leaf l)
            return false;

        if (l.Value.QuickDesign)
            ++_numQuickDesignEnabled;
        if (l.Value.WriteProtected())
            ++_numDesignsLocked;
        if (l.Value.ResetTemporarySettings)
            ++_numDesignsResetSettings;
        if (l.Value.ForcedRedraw)
            ++_numDesignsForcedRedraw;
        if (l.Value.ResetAdvancedDyes)
            ++_numDesignsResetDyes;
        if (l.Value.Materials.Count > 0)
        {
            ++_numDesignsWithAdvancedDyes;
            _numAdvancedDyes += l.Value.Materials.Count;
        }

        return true;
    }

    private int DrawDesignList()
    {
        ResetCounts();
        using var tree = ImUtf8.TreeNode(Loc.T("Currently Selected Objects"), ImGuiTreeNodeFlags.DefaultOpen | ImGuiTreeNodeFlags.NoTreePushOnOpen);
        ImGui.Separator();
        if (!tree)
            return selector.SelectedPaths.Count(CountLeaves);

        var sizeType             = new Vector2(ImGui.GetFrameHeight());
        var availableSizePercent = (ImGui.GetContentRegionAvail().X - sizeType.X - 4 * ImGui.GetStyle().CellPadding.X) / 100;
        var sizeMods             = availableSizePercent * 35;
        var sizeFolders          = availableSizePercent * 65;

        var numDesigns = 0;
        using (var table = ImUtf8.Table("mods"u8, 3, ImGuiTableFlags.RowBg))
        {
            if (!table)
                return selector.SelectedPaths.Count(l => l is DesignFileSystem.Leaf);

            ImUtf8.TableSetupColumn("type"u8, ImGuiTableColumnFlags.WidthFixed, sizeType.X);
            ImUtf8.TableSetupColumn("mod"u8,  ImGuiTableColumnFlags.WidthFixed, sizeMods);
            ImUtf8.TableSetupColumn("path"u8, ImGuiTableColumnFlags.WidthFixed, sizeFolders);

            var i = 0;
            foreach (var (fullName, path) in selector.SelectedPaths.Select(p => (p.FullName(), p))
                         .OrderBy(p => p.Item1, StringComparer.OrdinalIgnoreCase))
            {
                using var id = ImRaii.PushId(i++);
                var (icon, text) = path is DesignFileSystem.Leaf l
                    ? (FontAwesomeIcon.FileCircleMinus, l.Value.Name.Text)
                    : (FontAwesomeIcon.FolderMinus, string.Empty);
                ImGui.TableNextColumn();
                if (ImUtf8.IconButton(icon, Loc.T("Remove from selection."), sizeType))
                    selector.RemovePathFromMultiSelection(path);

                ImUtf8.DrawFrameColumn(text);
                ImUtf8.DrawFrameColumn(fullName);

                if (CountLeaves(path))
                    ++numDesigns;
            }
        }

        ImGui.Separator();
        return numDesigns;
    }

    private          string              _tag = string.Empty;
    private          int                 _numQuickDesignEnabled;
    private          int                 _numDesignsLocked;
    private          int                 _numDesignsForcedRedraw;
    private          int                 _numDesignsResetSettings;
    private          int                 _numDesignsResetDyes;
    private          int                 _numAdvancedDyes;
    private          int                 _numDesignsWithAdvancedDyes;
    private          int                 _numDesigns;
    private readonly List<Design>        _addDesigns    = [];
    private readonly List<(Design, int)> _removeDesigns = [];

    private float DrawMultiTagger(Vector2 width)
    {
        ImUtf8.TextFrameAligned(Loc.T("Multi Tagger:"));
        ImGui.SameLine();
        var offset = ImGui.GetItemRectSize().X + ImGui.GetStyle().WindowPadding.X;
        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - 2 * (width.X + ImGui.GetStyle().ItemSpacing.X));
        ImUtf8.InputText("##tag"u8, ref _tag, Loc.T("Tag Name..."));

        UpdateTagCache();
        var label = _addDesigns.Count > 0
            ? Loc.F("Add to {0} Designs", _addDesigns.Count)
            : Loc.T("Add");
        var tooltip = _addDesigns.Count == 0
            ? _tag.Length == 0
                ? Loc.T("No tag specified.")
                : Loc.F("All designs selected already contain the tag \"{0}\".", _tag)
            : Loc.F("Add the tag \"{0}\" to {1} designs as a local tag:\n\n\t{2}", _tag, _addDesigns.Count, string.Join("\n\t", _addDesigns.Select(m => m.Name.Text)));
        ImGui.SameLine();
        if (ImUtf8.ButtonEx(label, tooltip, width, _addDesigns.Count == 0))
            foreach (var design in _addDesigns)
                editor.AddTag(design, _tag);

        label = _removeDesigns.Count > 0
            ? Loc.F("Remove from {0} Designs", _removeDesigns.Count)
            : Loc.T("Remove");
        tooltip = _removeDesigns.Count == 0
            ? _tag.Length == 0
                ? Loc.T("No tag specified.")
                : Loc.F("No selected design contains the tag \"{0}\" locally.", _tag)
            : Loc.F("Remove the local tag \"{0}\" from {1} designs:\n\n\t{2}", _tag, _removeDesigns.Count, string.Join("\n\t", _removeDesigns.Select(m => m.Item1.Name.Text)));
        ImGui.SameLine();
        if (ImUtf8.ButtonEx(label, tooltip, width, _removeDesigns.Count == 0))
            foreach (var (design, index) in _removeDesigns)
                editor.RemoveTag(design, index);
        ImGui.Separator();
        return offset;
    }

    private void DrawMultiQuickDesignBar(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Multi QDB:"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var buttonWidth = new Vector2((ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2, 0);
        var diff        = _numDesigns - _numQuickDesignEnabled;
        var tt = diff == 0
            ? Loc.F("All {0} selected designs are already displayed in the quick design bar.", _numDesigns)
            : Loc.F("Display all {0} selected designs in the quick design bar. Changes {1} designs.", _numDesigns, diff);
        if (ImUtf8.ButtonEx(Loc.T("Display Selected Designs in QDB"), tt, buttonWidth, diff == 0))
        {
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.SetQuickDesign(design.Value, true);
        }

        ImGui.SameLine();
        tt = _numQuickDesignEnabled == 0
            ? Loc.F("All {0} selected designs are already hidden in the quick design bar.", _numDesigns)
            : Loc.F("Hide all {0} selected designs in the quick design bar. Changes {1} designs.", _numDesigns, _numQuickDesignEnabled);
        if (ImUtf8.ButtonEx(Loc.T("Hide Selected Designs in QDB"), tt, buttonWidth, _numQuickDesignEnabled == 0))
        {
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.SetQuickDesign(design.Value, false);
        }

        ImGui.Separator();
    }

    private void DrawMultiLock(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Multi Lock:"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var buttonWidth = new Vector2((ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2, 0);
        var diff        = _numDesigns - _numDesignsLocked;
        var tt = diff == 0
            ? Loc.F("All {0} selected designs are already write protected.", _numDesigns)
            : Loc.F("Write-protect all {0} designs. Changes {1} designs.", _numDesigns, diff);
        if (ImUtf8.ButtonEx(Loc.T("Turn Write-Protected"), tt, buttonWidth, diff == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.SetWriteProtection(design.Value, true);

        ImGui.SameLine();
        tt = _numDesignsLocked == 0
            ? Loc.F("None of the {0} selected designs are write-protected.", _numDesigns)
            : Loc.F("Remove the write protection of the {0} selected designs. Changes {1} designs.", _numDesigns, _numDesignsLocked);
        if (ImUtf8.ButtonEx(Loc.T("Remove Write-Protection"), tt, buttonWidth, _numDesignsLocked == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.SetWriteProtection(design.Value, false);
        ImGui.Separator();
    }

    private void DrawMultiResetSettings(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Settings:"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var buttonWidth = new Vector2((ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2, 0);
        var diff        = _numDesigns - _numDesignsResetSettings;
        var tt = diff == 0
            ? Loc.F("All {0} selected designs already reset temporary settings.", _numDesigns)
            : Loc.F("Make all {0} selected designs reset temporary settings. Changes {1} designs.", _numDesigns, diff);
        if (ImUtf8.ButtonEx(Loc.T("Set Reset Temp. Settings"), tt, buttonWidth, diff == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.ChangeResetTemporarySettings(design.Value, true);

        ImGui.SameLine();
        tt = _numDesignsResetSettings == 0
            ? Loc.F("None of the {0} selected designs reset temporary settings.", _numDesigns)
            : Loc.F("Stop all {0} selected designs from resetting temporary settings. Changes {1} designs.", _numDesigns, _numDesignsResetSettings);
        if (ImUtf8.ButtonEx(Loc.T("Remove Reset Temp. Settings"), tt, buttonWidth, _numDesignsResetSettings == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.ChangeResetTemporarySettings(design.Value, false);
        ImGui.Separator();
    }

    private void DrawMultiResetDyes(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Adv. Dyes:"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var buttonWidth = new Vector2((ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2, 0);
        var diff        = _numDesigns - _numDesignsResetDyes;
        var tt = diff == 0
            ? Loc.F("All {0} selected designs already reset advanced dyes.", _numDesigns)
            : Loc.F("Make all {0} selected designs reset advanced dyes. Changes {1} designs.", _numDesigns, diff);
        if (ImUtf8.ButtonEx(Loc.T("Set Reset Dyes"), tt, buttonWidth, diff == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.ChangeResetAdvancedDyes(design.Value, true);

        ImGui.SameLine();
        tt = _numDesignsLocked == 0
            ? Loc.F("None of the {0} selected designs reset advanced dyes.", _numDesigns)
            : Loc.F("Stop all {0} selected designs from resetting advanced dyes. Changes {1} designs.", _numDesigns, _numDesignsResetDyes);
        if (ImUtf8.ButtonEx(Loc.T("Remove Reset Dyes"), tt, buttonWidth, _numDesignsResetDyes == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.ChangeResetAdvancedDyes(design.Value, false);
        ImGui.Separator();
    }

    private void DrawMultiForceRedraw(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Redrawing:"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var buttonWidth = new Vector2((ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2, 0);
        var diff        = _numDesigns - _numDesignsForcedRedraw;
        var tt = diff == 0
            ? Loc.F("All {0} selected designs already force redraws.", _numDesigns)
            : Loc.F("Make all {0} designs force redraws. Changes {1} designs.", _numDesigns, diff);
        if (ImUtf8.ButtonEx(Loc.T("Force Redraws"), tt, buttonWidth, diff == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.ChangeForcedRedraw(design.Value, true);

        ImGui.SameLine();
        tt = _numDesignsLocked == 0
            ? Loc.F("None of the {0} selected designs force redraws.", _numDesigns)
            : Loc.F("Stop all {0} selected designs from forcing redraws. Changes {1} designs.", _numDesigns, _numDesignsForcedRedraw);
        if (ImUtf8.ButtonEx(Loc.T("Remove Forced Redraws"), tt, buttonWidth, _numDesignsForcedRedraw == 0))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
                editor.ChangeForcedRedraw(design.Value, false);
        ImGui.Separator();
    }

    private void DrawMultiColor(Vector2 width, float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Multi Colors:"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        _colorCombo.Draw("##color", _colorCombo.CurrentSelection ?? string.Empty, Loc.T("Select a design color."),
            ImGui.GetContentRegionAvail().X - 2 * (width.X + ImGui.GetStyle().ItemSpacing.X), ImGui.GetTextLineHeight());

        UpdateColorCache();
        var label = _addDesigns.Count > 0
            ? Loc.F("Set for {0} Designs", _addDesigns.Count)
            : Loc.T("Set");
        var tooltip = _addDesigns.Count == 0
            ? _colorCombo.CurrentSelection switch
            {
                null                       => Loc.T("No color specified."),
                DesignColors.AutomaticName => Loc.T("Use the other button to set to automatic."),
                _                          => Loc.F("All designs selected are already set to the color \"{0}\".", _colorCombo.CurrentSelection),
            }
            : Loc.F("Set the color of {0} designs to \"{1}\"\n\n\t{2}", _addDesigns.Count, _colorCombo.CurrentSelection, string.Join("\n\t", _addDesigns.Select(m => m.Name.Text)));
        ImGui.SameLine();
        if (ImUtf8.ButtonEx(label, tooltip, width, _addDesigns.Count == 0))
        {
            foreach (var design in _addDesigns)
                editor.ChangeColor(design, _colorCombo.CurrentSelection!);
        }

        label = _removeDesigns.Count > 0
            ? Loc.F("Unset {0} Designs", _removeDesigns.Count)
            : Loc.T("Unset");
        tooltip = _removeDesigns.Count == 0
            ? Loc.T("No selected design is set to a non-automatic color.")
            : Loc.F("Set {0} designs to use automatic color again:\n\n\t{1}", _removeDesigns.Count, string.Join("\n\t", _removeDesigns.Select(m => m.Item1.Name.Text)));
        ImGui.SameLine();
        if (ImUtf8.ButtonEx(label, tooltip, width, _removeDesigns.Count == 0))
        {
            foreach (var (design, _) in _removeDesigns)
                editor.ChangeColor(design, string.Empty);
        }

        ImGui.Separator();
    }

    private void DrawAdvancedButtons(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Delete Adv."));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var enabled = config.DeleteDesignModifier.IsActive();
        var tt = _numDesignsWithAdvancedDyes is 0
            ? Loc.T("No selected designs contain any advanced dyes.")
            : Loc.F("Delete {0} advanced dyes from {1} of the selected designs.", _numAdvancedDyes, _numDesignsWithAdvancedDyes);
        if (ImUtf8.ButtonEx(Loc.T("Delete All Advanced Dyes"), tt, new Vector2(ImGui.GetContentRegionAvail().X, 0),
                !enabled || _numDesignsWithAdvancedDyes is 0))

            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
            {
                while (design.Value.Materials.Count > 0)
                    editor.ChangeMaterialValue(design.Value, MaterialValueIndex.FromKey(design.Value.Materials[0].Item1), null);
            }

        if (!enabled && _numDesignsWithAdvancedDyes is not 0)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking to delete.", config.DeleteDesignModifier));
        ImGui.Separator();
    }

    private void DrawApplicationButtons(float offset)
    {
        ImUtf8.TextFrameAligned(Loc.T("Application"));
        ImGui.SameLine(offset, ImGui.GetStyle().ItemSpacing.X);
        var   width     = new Vector2((ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2, 0);
        var   enabled   = config.DeleteDesignModifier.IsActive();
        bool? equip     = null;
        bool? customize = null;
        var   group     = ImUtf8.Group();
        if (ImUtf8.ButtonEx(Loc.T("Disable Everything"),
                _numDesigns > 0
                    ? Loc.F("Disable application of everything, including any existing advanced dyes, advanced customizations, crests and wetness for all {0} designs.", _numDesigns)
                    : Loc.T("No designs selected."), width, !enabled))
        {
            equip     = false;
            customize = false;
        }

        if (!enabled)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking.", config.DeleteDesignModifier));

        ImGui.SameLine();
        if (ImUtf8.ButtonEx(Loc.T("Enable Everything"),
                _numDesigns > 0
                    ? Loc.F("Enable application of everything, including any existing advanced dyes, advanced customizations, crests and wetness for all {0} designs.", _numDesigns)
                    : Loc.T("No designs selected."), width, !enabled))
        {
            equip     = true;
            customize = true;
        }

        if (!enabled)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking.", config.DeleteDesignModifier));

        if (ImUtf8.ButtonEx(Loc.T("Equipment Only"),
                _numDesigns > 0
                    ? Loc.F("Enable application of anything related to gear, disable anything that is not related to gear for all {0} designs.", _numDesigns)
                    : Loc.T("No designs selected."), width, !enabled))
        {
            equip     = true;
            customize = false;
        }

        if (!enabled)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking.", config.DeleteDesignModifier));

        ImGui.SameLine();
        if (ImUtf8.ButtonEx(Loc.T("Customization Only"),
                _numDesigns > 0
                    ? Loc.F("Enable application of anything related to customization, disable anything that is not related to customization for all {0} designs.", _numDesigns)
                    : Loc.T("No designs selected."), width, !enabled))
        {
            equip     = false;
            customize = true;
        }

        if (!enabled)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking.", config.DeleteDesignModifier));

        if (ImUtf8.ButtonEx(Loc.T("Default Application"),
                _numDesigns > 0
                    ? Loc.F("Set the application rules to the default values as if the {0} were newly created,without any advanced features or wetness.", _numDesigns)
                    : Loc.T("No designs selected."), width, !enabled))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>().Select(l => l.Value))
            {
                editor.ChangeApplyMulti(design, true, true, true, false, true, true, false, true);
                editor.ChangeApplyMeta(design, MetaIndex.Wetness, false);
            }

        if (!enabled)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking.", config.DeleteDesignModifier));

        ImGui.SameLine();
        if (ImUtf8.ButtonEx(Loc.T("Disable Advanced"), _numDesigns > 0
                ? Loc.F("Disable all advanced dyes and customizations but keep everything else as is for all {0} designs.", _numDesigns)
                : Loc.T("No designs selected."), width, !enabled))
            foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>().Select(l => l.Value))
                editor.ChangeApplyMulti(design, null, null, null, false, null, null, false, null);

        if (!enabled)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("Hold {0} while clicking.", config.DeleteDesignModifier));

        group.Dispose();
        ImGui.Separator();
        if (equip is null && customize is null)
            return;

        foreach (var design in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>().Select(l => l.Value))
        {
            editor.ChangeApplyMulti(design, equip, customize, equip, customize.HasValue && !customize.Value ? false : null, null, equip, equip,
                equip);
            if (equip.HasValue)
            {
                editor.ChangeApplyMeta(design, MetaIndex.HatState,    equip.Value);
                editor.ChangeApplyMeta(design, MetaIndex.VisorState,  equip.Value);
                editor.ChangeApplyMeta(design, MetaIndex.WeaponState, equip.Value);
            }

            if (customize.HasValue)
                editor.ChangeApplyMeta(design, MetaIndex.Wetness, customize.Value);
        }
    }

    private void UpdateTagCache()
    {
        _addDesigns.Clear();
        _removeDesigns.Clear();
        if (_tag.Length == 0)
            return;

        foreach (var leaf in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
        {
            var index = leaf.Value.Tags.AsEnumerable().IndexOf(_tag);
            if (index >= 0)
                _removeDesigns.Add((leaf.Value, index));
            else
                _addDesigns.Add(leaf.Value);
        }
    }

    private void UpdateColorCache()
    {
        _addDesigns.Clear();
        _removeDesigns.Clear();
        var selection = _colorCombo.CurrentSelection ?? DesignColors.AutomaticName;
        foreach (var leaf in selector.SelectedPaths.OfType<DesignFileSystem.Leaf>())
        {
            if (leaf.Value.Color.Length > 0)
                _removeDesigns.Add((leaf.Value, 0));
            if (selection != DesignColors.AutomaticName && leaf.Value.Color != selection)
                _addDesigns.Add(leaf.Value);
        }
    }
}
