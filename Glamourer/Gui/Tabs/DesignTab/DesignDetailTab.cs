using Dalamud.Interface;
using Dalamud.Interface.ImGuiNotification;
using Glamourer.Designs;
using Glamourer.Services;
using Dalamud.Bindings.ImGui;
using OtterGui;
using OtterGui.Classes;
using OtterGui.Raii;
using OtterGui.Text;
using OtterGui.Widgets;

namespace Glamourer.Gui.Tabs.DesignTab;

public class DesignDetailTab
{
    private readonly SaveService              _saveService;
    private readonly Configuration            _config;
    private readonly DesignFileSystemSelector _selector;
    private readonly DesignFileSystem         _fileSystem;
    private readonly DesignManager            _manager;
    private readonly DesignColors             _colors;
    private readonly DesignColorCombo         _colorCombo;
    private readonly TagButtons               _tagButtons = new();

    private string? _newPath;
    private string? _newDescription;
    private string? _newName;

    private bool                   _editDescriptionMode;
    private Design?                _changeDesign;
    private DesignFileSystem.Leaf? _changeLeaf;

    public DesignDetailTab(SaveService saveService, DesignFileSystemSelector selector, DesignManager manager, DesignFileSystem fileSystem,
        DesignColors colors, Configuration config)
    {
        _saveService = saveService;
        _selector    = selector;
        _manager     = manager;
        _fileSystem  = fileSystem;
        _colors      = colors;
        _config      = config;
        _colorCombo  = new DesignColorCombo(_colors, false);
    }

    public void Draw()
    {
        using var h = DesignPanelFlag.DesignDetails.Header(_config);
        if (!h)
            return;

        DrawDesignInfoTable();
        DrawDescription();
        ImGui.NewLine();
    }


    private void DrawDesignInfoTable()
    {
        using var style = ImRaii.PushStyle(ImGuiStyleVar.ButtonTextAlign, new Vector2(0, 0.5f));
        using var table = ImUtf8.Table("Details"u8, 2);
        if (!table)
            return;

        ImUtf8.TableSetupColumn(Loc.T("Type"), ImGuiTableColumnFlags.WidthFixed, ImUtf8.CalcTextSize(Loc.T("Reset Temporary Settings")).X);
        ImUtf8.TableSetupColumn(Loc.T("Data"), ImGuiTableColumnFlags.WidthStretch);

        ImUtf8.DrawFrameColumn(Loc.T("Design Name"));
        ImGui.TableNextColumn();
        var width = new Vector2(ImGui.GetContentRegionAvail().X, 0);
        var name  = _newName ?? _selector.Selected!.Name;
        ImGui.SetNextItemWidth(width.X);
        if (ImUtf8.InputText("##Name"u8, ref name))
        {
            _newName      = name;
            _changeDesign = _selector.Selected;
        }

        if (ImGui.IsItemDeactivatedAfterEdit() && _changeDesign != null)
        {
            _manager.Rename(_changeDesign, name);
            _newName      = null;
            _changeDesign = null;
        }

        var identifier = _selector.Selected!.Identifier.ToString();
        ImUtf8.DrawFrameColumn(Loc.T("Unique Identifier"));
        ImGui.TableNextColumn();
        var fileName = _saveService.FileNames.DesignFile(_selector.Selected!);
        using (ImRaii.PushFont(UiBuilder.MonoFont))
        {
            if (ImGui.Button(identifier, width))
                try
                {
                    Process.Start(new ProcessStartInfo(fileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Glamourer.Messager.NotificationMessage(ex, Loc.F("Could not open file {0}.", fileName), Loc.F("Could not open file {0}", fileName),
                        NotificationType.Warning);
                }

            if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
                ImGui.SetClipboardText(identifier);
        }

        ImUtf8.HoverTooltip(
            Loc.F("Open the file\n\t{0}\ncontaining this design in the .json-editor of your choice.\n\nRight-Click to copy identifier to clipboard.", fileName));

        ImUtf8.DrawFrameColumn(Loc.T("Full Selector Path"));
        ImGui.TableNextColumn();
        var path = _newPath ?? _selector.SelectedLeaf!.FullName();
        ImGui.SetNextItemWidth(width.X);
        if (ImUtf8.InputText("##Path"u8, ref path))
        {
            _newPath    = path;
            _changeLeaf = _selector.SelectedLeaf!;
        }

        if (ImGui.IsItemDeactivatedAfterEdit() && _changeLeaf != null)
            try
            {
                _fileSystem.RenameAndMove(_changeLeaf, path);
                _newPath    = null;
                _changeLeaf = null;
            }
            catch (Exception ex)
            {
                Glamourer.Messager.NotificationMessage(ex, ex.Message, Loc.T("Could not rename or move design"), NotificationType.Error);
            }

        ImUtf8.DrawFrameColumn(Loc.T("Quick Design Bar"));
        ImGui.TableNextColumn();
        if (ImUtf8.RadioButton(Loc.T("Display##qdb"), _selector.Selected.QuickDesign))
            _manager.SetQuickDesign(_selector.Selected!, true);
        var hovered = ImGui.IsItemHovered();
        ImGui.SameLine();
        if (ImUtf8.RadioButton(Loc.T("Hide##qdb"), !_selector.Selected.QuickDesign))
            _manager.SetQuickDesign(_selector.Selected!, false);
        if (hovered || ImGui.IsItemHovered())
        {
            using var tt = ImUtf8.Tooltip();
            ImUtf8.Text(Loc.T("Display or hide this design in your quick design bar."));
        }

        var forceRedraw = _selector.Selected!.ForcedRedraw;
        ImUtf8.DrawFrameColumn(Loc.T("Force Redrawing"));
        ImGui.TableNextColumn();
        if (ImUtf8.Checkbox("##ForceRedraw"u8, ref forceRedraw))
            _manager.ChangeForcedRedraw(_selector.Selected!, forceRedraw);
        ImUtf8.HoverTooltip(Loc.T("Set this design to always force a redraw when it is applied through any means."));

        var resetAdvancedDyes = _selector.Selected!.ResetAdvancedDyes;
        ImUtf8.DrawFrameColumn(Loc.T("Reset Advanced Dyes"));
        ImGui.TableNextColumn();
        if (ImUtf8.Checkbox("##ResetAdvancedDyes"u8, ref resetAdvancedDyes))
            _manager.ChangeResetAdvancedDyes(_selector.Selected!, resetAdvancedDyes);
        ImUtf8.HoverTooltip(Loc.T("Set this design to reset any previously applied advanced dyes when it is applied through any means."));

        var resetTemporarySettings = _selector.Selected!.ResetTemporarySettings;
        ImUtf8.DrawFrameColumn(Loc.T("Reset Temporary Settings"));
        ImGui.TableNextColumn();
        if (ImUtf8.Checkbox("##ResetTemporarySettings"u8, ref resetTemporarySettings))
            _manager.ChangeResetTemporarySettings(_selector.Selected!, resetTemporarySettings);
        ImUtf8.HoverTooltip(
            Loc.T("Set this design to reset any temporary settings previously applied to the associated collection when it is applied through any means."));

        ImUtf8.DrawFrameColumn(Loc.T("Color"));
        var colorName = _selector.Selected!.Color.Length == 0 ? DesignColors.AutomaticName : _selector.Selected!.Color;
        ImGui.TableNextColumn();
        if (_colorCombo.Draw("##colorCombo", colorName, Loc.T("Associate a color with this design.\n")
              + Loc.T("Right-Click to revert to automatic coloring.\n")
              + Loc.T("Hold Control and scroll the mousewheel to scroll."),
                width.X - ImGui.GetStyle().ItemSpacing.X - ImGui.GetFrameHeight(), ImGui.GetTextLineHeight())
         && _colorCombo.CurrentSelection != null)
        {
            colorName = _colorCombo.CurrentSelection is DesignColors.AutomaticName ? string.Empty : _colorCombo.CurrentSelection;
            _manager.ChangeColor(_selector.Selected!, colorName);
        }

        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
            _manager.ChangeColor(_selector.Selected!, string.Empty);

        if (_colors.TryGetValue(_selector.Selected!.Color, out var currentColor))
        {
            ImGui.SameLine();
            if (DesignColorUi.DrawColorButton(Loc.F("Color associated with {0}", _selector.Selected!.Color), currentColor, out var newColor))
                _colors.SetColor(_selector.Selected!.Color, newColor);
        }
        else if (_selector.Selected!.Color.Length != 0)
        {
            ImGui.SameLine();
            ImUtf8.Icon(FontAwesomeIcon.ExclamationCircle, Loc.T("The color associated with this design does not exist."), _colors.MissingColor);
        }

        ImUtf8.DrawFrameColumn(Loc.T("Creation Date"));
        ImGui.TableNextColumn();
        ImGuiUtil.DrawTextButton(_selector.Selected!.CreationDate.LocalDateTime.ToString("F"), width, 0);

        ImUtf8.DrawFrameColumn(Loc.T("Last Update Date"));
        ImGui.TableNextColumn();
        ImGuiUtil.DrawTextButton(_selector.Selected!.LastEdit.LocalDateTime.ToString("F"), width, 0);

        ImUtf8.DrawFrameColumn(Loc.T("Tags"));
        ImGui.TableNextColumn();
        DrawTags();
    }

    private void DrawTags()
    {
        var idx = _tagButtons.Draw(string.Empty, string.Empty, _selector.Selected!.Tags, out var editedTag);
        if (idx < 0)
            return;

        if (idx < _selector.Selected!.Tags.Length)
        {
            if (editedTag.Length == 0)
                _manager.RemoveTag(_selector.Selected!, idx);
            else
                _manager.RenameTag(_selector.Selected!, idx, editedTag);
        }
        else
        {
            _manager.AddTag(_selector.Selected!, editedTag);
        }
    }

    private void DrawDescription()
    {
        var desc = _selector.Selected!.Description;
        var size = new Vector2(ImGui.GetContentRegionAvail().X, 12 * ImGui.GetTextLineHeightWithSpacing());
        if (!_editDescriptionMode)
        {
            using (var textBox = ImUtf8.ListBox("##desc"u8, size))
            {
                ImUtf8.TextWrapped(desc);
            }

            if (ImUtf8.Button(Loc.T("Edit Description")))
                _editDescriptionMode = true;
        }
        else
        {
            var edit = _newDescription ?? desc;
            if (ImUtf8.InputMultiLine("##desc"u8, ref edit, size))
                _newDescription = edit;

            if (ImGui.IsItemDeactivatedAfterEdit())
            {
                _manager.ChangeDescription(_selector.Selected!, edit);
                _newDescription = null;
            }

            if (ImUtf8.Button(Loc.T("Stop Editing")))
                _editDescriptionMode = false;
        }
    }
}
