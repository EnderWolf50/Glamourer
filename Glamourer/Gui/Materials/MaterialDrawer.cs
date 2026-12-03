using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Glamourer.Designs;
using Glamourer.Interop.Material;
using Dalamud.Bindings.ImGui;
using OtterGui;
using OtterGui.Services;
using OtterGui.Text;
using Penumbra.GameData.Enums;
using Penumbra.GameData.Files.MaterialStructs;
using Penumbra.GameData.Gui;

namespace Glamourer.Gui.Materials;

public class MaterialDrawer(DesignManager _designManager, Configuration _config) : IService
{
    public const float GlossWidth            = 100;
    public const float SpecularStrengthWidth = 125;

    private int                _newMaterialIdx;
    private int                _newRowIdx;
    private MaterialValueIndex _newKey = MaterialValueIndex.FromSlot(EquipSlot.Head);

    private Vector2 _buttonSize;
    private float   _spacing;

    public void Draw(Design design)
    {
        var available = ImGui.GetContentRegionAvail().X;
        _spacing    = ImGui.GetStyle().ItemInnerSpacing.X;
        _buttonSize = new Vector2(ImGui.GetFrameHeight());
        var colorWidth = 4 * _buttonSize.X
          + (GlossWidth + SpecularStrengthWidth) * ImGuiHelpers.GlobalScale
          + 6 * _spacing
          + ImUtf8.CalcTextSize(Loc.T("Revert")).X;
        DrawMultiButtons(design);
        ImUtf8.Dummy(0);
        ImGui.Separator();
        ImUtf8.Dummy(0);
        if (available > 1.95 * colorWidth)
            DrawSingleRow(design);
        else
            DrawTwoRow(design);
        DrawNew(design);
    }

    private void DrawMultiButtons(Design design)
    {
        var any      = design.Materials.Count > 0;
        var disabled = !_config.DeleteDesignModifier.IsActive();
        var size     = new Vector2(200 * ImUtf8.GlobalScale, 0);
        if (ImUtf8.ButtonEx(Loc.T("Enable All Advanced Dyes"),
                any
                    ? Loc.T("Enable the application of all contained advanced dyes without deleting them.")
                    : Loc.T("This design does not contain any advanced dyes."), size,
                !any || disabled))
            _designManager.ChangeApplyMulti(design, null, null, null, null, null, null, true, null);
        ;
        if (disabled && any)
            ImUtf8.HoverTooltip(Loc.F("Hold {0} while clicking to enable.", _config.DeleteDesignModifier));
        ImGui.SameLine();
        if (ImUtf8.ButtonEx(Loc.T("Disable All Advanced Dyes"),
                any
                    ? Loc.T("Disable the application of all contained advanced dyes without deleting them.")
                    : Loc.T("This design does not contain any advanced dyes."), size,
                !any || disabled))
            _designManager.ChangeApplyMulti(design, null, null, null, null, null, null, false, null);
        if (disabled && any)
            ImUtf8.HoverTooltip(Loc.F("Hold {0} while clicking to disable.", _config.DeleteDesignModifier));

        if (ImUtf8.ButtonEx(Loc.T("Delete All Advanced Dyes"), any ? string.Empty : Loc.T("This design does not contain any advanced dyes."), size,
                !any || disabled))
            while (design.Materials.Count > 0)
                _designManager.ChangeMaterialValue(design, MaterialValueIndex.FromKey(design.Materials[0].Item1), null);

        if (disabled && any)
            ImUtf8.HoverTooltip(Loc.F("Hold {0} while clicking to delete.", _config.DeleteDesignModifier));
    }

    private void DrawName(MaterialValueIndex index)
    {
        using var style = ImRaii.PushStyle(ImGuiStyleVar.ButtonTextAlign, new Vector2(0.05f, 0.5f));
        ImUtf8.TextFramed(index.ToTwLabel(), 0, new Vector2((GlossWidth + SpecularStrengthWidth) * ImGuiHelpers.GlobalScale + _spacing, 0),
            borderColor: ImGui.GetColorU32(ImGuiCol.Text));
    }

    private void DrawSingleRow(Design design)
    {
        for (var i = 0; i < design.Materials.Count; ++i)
        {
            using var id = ImRaii.PushId(i);
            var (idx, value) = design.Materials[i];
            var key = MaterialValueIndex.FromKey(idx);

            DrawName(key);
            ImGui.SameLine(0, _spacing);
            DeleteButton(design, key, ref i);
            ImGui.SameLine(0, _spacing);
            CopyButton(value.Value);
            ImGui.SameLine(0, _spacing);
            PasteButton(design, key);
            ImGui.SameLine(0, _spacing);
            using var disabled = ImRaii.Disabled(design.WriteProtected());
            EnabledToggle(design, key, value.Enabled);
            ImGui.SameLine(0, _spacing);
            DrawRow(design, key, value.Value, value.Revert);
            ImGui.SameLine(0, _spacing);
            RevertToggle(design, key, value.Revert);
        }
    }

    private void DrawTwoRow(Design design)
    {
        for (var i = 0; i < design.Materials.Count; ++i)
        {
            using var id = ImRaii.PushId(i);
            var (idx, value) = design.Materials[i];
            var key = MaterialValueIndex.FromKey(idx);

            DrawName(key);
            ImGui.SameLine(0, _spacing);
            DeleteButton(design, key, ref i);
            ImGui.SameLine(0, _spacing);
            CopyButton(value.Value);
            ImGui.SameLine(0, _spacing);
            PasteButton(design, key);
            ImGui.SameLine(0, _spacing);
            EnabledToggle(design, key, value.Enabled);


            DrawRow(design, key, value.Value, value.Revert);
            ImGui.SameLine(0, _spacing);
            RevertToggle(design, key, value.Revert);
            ImGui.Separator();
        }
    }

    private void DeleteButton(Design design, MaterialValueIndex index, ref int idx)
    {
        var deleteEnabled = _config.DeleteDesignModifier.IsActive();
        if (!ImUtf8.IconButton(FontAwesomeIcon.Trash,
                Loc.F("Delete this color row.{0}", deleteEnabled ? string.Empty : Loc.F("\nHold {0} to delete.", _config.DeleteDesignModifier)), disabled:
                !deleteEnabled || design.WriteProtected()))
            return;

        _designManager.ChangeMaterialValue(design, index, null);
        --idx;
    }

    private void CopyButton(in ColorRow row)
    {
        if (ImUtf8.IconButton(FontAwesomeIcon.Clipboard, Loc.T("Export this row to your clipboard."), default, false))
            ColorRowClipboard.Row = row;
    }

    private void PasteButton(Design design, MaterialValueIndex index)
    {
        if (ImUtf8.IconButton(FontAwesomeIcon.Paste, Loc.T("Import an exported row from your clipboard onto this row."),
                disabled: !ColorRowClipboard.IsSet || design.WriteProtected()))
            _designManager.ChangeMaterialValue(design, index, ColorRowClipboard.Row);
    }

    private void EnabledToggle(Design design, MaterialValueIndex index, bool enabled)
    {
        if (ImUtf8.Checkbox(Loc.T("Enabled"), ref enabled))
            _designManager.ChangeApplyMaterialValue(design, index, enabled);
    }

    private void RevertToggle(Design design, MaterialValueIndex index, bool revert)
    {
        if (ImUtf8.Checkbox(Loc.T("Revert"), ref revert))
            _designManager.ChangeMaterialRevert(design, index, revert);
        ImUtf8.HoverTooltip(
            Loc.T("If this is checked, Glamourer will try to revert the advanced dye row to its game state instead of applying a specific row."));
    }

    public sealed class MaterialSlotCombo;

    private void DrawSlotCombo()
    {
        var width = ImUtf8.CalcTextSize(EquipSlot.OffHand.ToTwName()).X + ImGui.GetFrameHeightWithSpacing();
        ImGui.SetNextItemWidth(width);
        using var combo = ImUtf8.Combo("##slot"u8, _newKey.ToTwSlotName());
        if (combo)
        {
            var currentSlot = _newKey.ToEquipSlot();
            foreach (var tmpSlot in EquipSlotExtensions.FullSlots)
            {
                if (ImUtf8.Selectable(tmpSlot.ToTwName(), tmpSlot == currentSlot) && currentSlot != tmpSlot)
                    _newKey = MaterialValueIndex.FromSlot(tmpSlot) with
                    {
                        MaterialIndex = (byte)_newMaterialIdx,
                        RowIndex = (byte)_newRowIdx,
                    };
            }

            var currentBonus = _newKey.ToBonusSlot();
            foreach (var bonusSlot in BonusExtensions.AllFlags)
            {
                if (ImUtf8.Selectable(bonusSlot.ToTwName(), bonusSlot == currentBonus) && bonusSlot != currentBonus)
                    _newKey = MaterialValueIndex.FromSlot(bonusSlot) with
                    {
                        MaterialIndex = (byte)_newMaterialIdx,
                        RowIndex = (byte)_newRowIdx,
                    };
            }
        }

        ImUtf8.HoverTooltip(Loc.T("Choose a slot for an advanced dye row."));
    }

    public void DrawNew(Design design)
    {
        DrawSlotCombo();
        ImUtf8.SameLineInner();
        DrawMaterialIdxDrag();
        ImUtf8.SameLineInner();
        DrawRowIdxDrag();
        ImUtf8.SameLineInner();
        var exists = design.GetMaterialDataRef().TryGetValue(_newKey, out _);
        if (ImUtf8.ButtonEx(Loc.T("Add New Row"),
                exists ? Loc.T("The selected advanced dye row already exists.") : Loc.T("Add the selected advanced dye row."), Vector2.Zero,
                exists || design.WriteProtected()))
            _designManager.ChangeMaterialValue(design, _newKey, ColorRow.Empty);
    }

    private void DrawMaterialIdxDrag()
    {
        ImGui.SetNextItemWidth(ImUtf8.CalcTextSize("Material AA"u8).X);
        var format = Loc.F("Material {0}", (char)('A' + _newMaterialIdx));
        if (ImUtf8.DragScalar("##Material"u8, ref _newMaterialIdx, format, 0, MaterialService.MaterialsPerModel - 1, 0.01f,
                ImGuiSliderFlags.NoInput))
        {
            _newMaterialIdx = Math.Clamp(_newMaterialIdx, 0, MaterialService.MaterialsPerModel - 1);
            _newKey         = _newKey with { MaterialIndex = (byte)_newMaterialIdx };
        }

        ImUtf8.HoverTooltip(Loc.T("Drag this to the left or right to change its value."));
    }

    private void DrawRowIdxDrag()
    {
        ImGui.SetNextItemWidth(ImUtf8.CalcTextSize("Row 0000"u8).X);
        var format = Loc.F("Row {0}{1}", _newRowIdx / 2 + 1, (char)(_newRowIdx % 2 + 'A'));
        if (ImUtf8.DragScalar("##Row"u8, ref _newRowIdx, format, 0, ColorTable.NumRows - 1, 0.01f, ImGuiSliderFlags.NoInput))
        {
            _newRowIdx = Math.Clamp(_newRowIdx, 0, ColorTable.NumRows - 1);
            _newKey    = _newKey with { RowIndex = (byte)_newRowIdx };
        }

        ImUtf8.HoverTooltip(Loc.T("Drag this to the left or right to change its value."));
    }

    private void DrawRow(Design design, MaterialValueIndex index, in ColorRow row, bool disabled)
    {
        var tmp = row;
        using var _ = ImRaii.Disabled(disabled);
        var applied = ImGuiUtil.ColorPicker("##diffuse", Loc.T("Change the diffuse value for this row."), row.Diffuse, v => tmp.Diffuse = v, "D");
        ImUtf8.SameLineInner();
        applied |= ImGuiUtil.ColorPicker("##specular", Loc.T("Change the specular value for this row."), row.Specular, v => tmp.Specular = v, "S");
        ImUtf8.SameLineInner();
        applied |= ImGuiUtil.ColorPicker("##emissive", Loc.T("Change the emissive value for this row."), row.Emissive, v => tmp.Emissive = v, "E");
        ImUtf8.SameLineInner();
        ImGui.SetNextItemWidth(GlossWidth * ImGuiHelpers.GlobalScale);
        applied |= AdvancedDyePopup.DragGloss(ref tmp.GlossStrength);
        ImUtf8.HoverTooltip(Loc.T("Change the gloss strength for this row."));
        ImUtf8.SameLineInner();
        ImGui.SetNextItemWidth(SpecularStrengthWidth * ImGuiHelpers.GlobalScale);
        applied |= AdvancedDyePopup.DragSpecularStrength(ref tmp.SpecularStrength);
        ImUtf8.HoverTooltip(Loc.T("Change the specular strength for this row."));
        if (applied)
            _designManager.ChangeMaterialValue(design, index, tmp);
    }
}
