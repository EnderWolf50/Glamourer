using Dalamud.Interface;
using Dalamud.Interface.ImGuiNotification;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Glamourer.Designs;
using Glamourer.Gui.Customization;
using Glamourer.Gui.Equipment;
using Glamourer.Gui.Tabs.DesignTab;
using Glamourer.State;
using Dalamud.Bindings.ImGui;
using OtterGui;
using OtterGui.Classes;
using OtterGui.Raii;
using OtterGui.Text;
using Penumbra.GameData.Enums;
using Penumbra.GameData.Interop;
using static Glamourer.Gui.Tabs.HeaderDrawer;

namespace Glamourer.Gui.Tabs.NpcTab;

public class NpcPanel
{
    private readonly Configuration          _config;
    private readonly DesignColorCombo       _colorCombo;
    private          string                 _newName = string.Empty;
    private          DesignBase?            _newDesign;
    private readonly NpcSelector            _selector;
    private readonly LocalNpcAppearanceData _favorites;
    private readonly CustomizationDrawer    _customizeDrawer;
    private readonly EquipmentDrawer        _equipDrawer;
    private readonly DesignConverter        _converter;
    private readonly DesignManager          _designManager;
    private readonly StateManager           _state;
    private readonly ActorObjectManager     _objects;
    private readonly DesignColors           _colors;
    private readonly Button[]               _leftButtons;
    private readonly Button[]               _rightButtons;

    public NpcPanel(NpcSelector selector,
        LocalNpcAppearanceData favorites,
        CustomizationDrawer customizeDrawer,
        EquipmentDrawer equipDrawer,
        DesignConverter converter,
        DesignManager designManager,
        StateManager state,
        ActorObjectManager objects,
        DesignColors colors,
        Configuration config)
    {
        _selector        = selector;
        _favorites       = favorites;
        _customizeDrawer = customizeDrawer;
        _equipDrawer     = equipDrawer;
        _converter       = converter;
        _designManager   = designManager;
        _state           = state;
        _objects         = objects;
        _colors          = colors;
        _config          = config;
        _colorCombo      = new DesignColorCombo(colors, true);
        _leftButtons =
        [
            new ExportToClipboardButton(this),
            new SaveAsDesignButton(this),
        ];
        _rightButtons =
        [
            new FavoriteButton(this),
        ];
    }

    public void Draw()
    {
        using var group = ImRaii.Group();

        DrawHeader();
        DrawPanel();
    }

    private void DrawHeader()
    {
        HeaderDrawer.Draw(_selector.HasSelection ? _selector.Selection.Name : Loc.T("No Selection"), ColorId.NormalDesign.Value(),
            ImGui.GetColorU32(ImGuiCol.FrameBg), _leftButtons, _rightButtons);
        SaveDesignDrawPopup();
    }

    private sealed class FavoriteButton(NpcPanel panel) : Button
    {
        protected override string Description
            => panel._favorites.IsFavorite(panel._selector.Selection)
                ? Loc.T("Remove this NPC appearance from your favorites.")
                : Loc.T("Add this NPC Appearance to your favorites.");

        protected override uint TextColor
            => panel._favorites.IsFavorite(panel._selector.Selection)
                ? ColorId.FavoriteStarOn.Value()
                : 0x80000000;

        protected override FontAwesomeIcon Icon
            => FontAwesomeIcon.Star;

        public override bool Visible
            => panel._selector.HasSelection;

        protected override void OnClick()
            => panel._favorites.ToggleFavorite(panel._selector.Selection);
    }

    private void SaveDesignDrawPopup()
    {
        if (!ImGuiUtil.OpenNameField(Loc.T("Save as Design"), ref _newName))
            return;

        if (_newDesign != null && _newName.Length > 0)
            _designManager.CreateClone(_newDesign, _newName, true);
        _newDesign = null;
        _newName   = string.Empty;
    }

    private void DrawPanel()
    {
        using var table = ImUtf8.Table("##Panel", 1, ImGuiTableFlags.BordersOuter | ImGuiTableFlags.ScrollY, ImGui.GetContentRegionAvail());
        if (!table || !_selector.HasSelection)
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableNextColumn();
        ImGui.Dummy(Vector2.Zero);
        DrawButtonRow();

        ImGui.TableNextColumn();
        DrawCustomization();
        DrawEquipment();
        DrawAppearanceInfo();
    }

    private void DrawButtonRow()
    {
        DrawApplyToSelf();
        ImGui.SameLine();
        DrawApplyToTarget();
    }

    private void DrawCustomization()
    {
        if (_config.HideDesignPanel.HasFlag(DesignPanelFlag.Customization))
            return;

        var header = _selector.Selection.ModelId == 0
            ? Loc.T("Customization")
            : Loc.F("Customization (Model Id #{0})###Customization", _selector.Selection.ModelId);
        var       expand = _config.AutoExpandDesignPanel.HasFlag(DesignPanelFlag.Customization);
        using var h      = ImUtf8.CollapsingHeaderId(header, expand ? ImGuiTreeNodeFlags.DefaultOpen : ImGuiTreeNodeFlags.None);
        if (!h)
            return;

        _customizeDrawer.Draw(_selector.Selection.Customize, true, true);
        ImGui.Dummy(new Vector2(ImGui.GetTextLineHeight() / 2));
    }

    private void DrawEquipment()
    {
        using var h = DesignPanelFlag.Equipment.Header(_config);
        if (!h)
            return;

        _equipDrawer.Prepare();
        var designData = ToDesignData();

        foreach (var slot in EquipSlotExtensions.EqdpSlots)
        {
            var data = new EquipDrawData(slot, designData) { Locked = true };
            _equipDrawer.DrawEquip(data);
        }

        var mainhandData = new EquipDrawData(EquipSlot.MainHand, designData) { Locked = true };
        var offhandData  = new EquipDrawData(EquipSlot.OffHand,  designData) { Locked = true };
        _equipDrawer.DrawWeapons(mainhandData, offhandData, false);

        ImGui.Dummy(new Vector2(ImGui.GetTextLineHeight() / 2));
        EquipmentDrawer.DrawMetaToggle(ToggleDrawData.FromValue(MetaIndex.VisorState, _selector.Selection.VisorToggled));
        ImGui.Dummy(new Vector2(ImGui.GetTextLineHeight() / 2));
    }

    private DesignData ToDesignData()
    {
        var selection  = _selector.Selection;
        var items      = _converter.FromDrawData(selection.Equip.ToArray(), selection.Mainhand, selection.Offhand, true).ToArray();
        var designData = new DesignData { Customize = selection.Customize };
        foreach (var (slot, item, stain) in items)
        {
            designData.SetItem(slot, item);
            designData.SetStain(slot, stain);
        }

        return designData;
    }

    private void DrawApplyToSelf()
    {
        var (id, data) = _objects.PlayerData;
        if (!ImUtf8.ButtonEx(Loc.T("Apply to Yourself"),
                Loc.T("Apply the current NPC appearance to your character.\nHold Control to only apply gear.\nHold Shift to only apply customizations."),
                Vector2.Zero, !data.Valid))
            return;

        if (_state.GetOrCreate(id, data.Objects[0], out var state))
        {
            var design = _converter.Convert(ToDesignData(), new StateMaterialManager(), ApplicationRules.NpcFromModifiers());
            _state.ApplyDesign(state, design, ApplySettings.Manual with { IsFinal = true });
        }
    }

    private void DrawApplyToTarget()
    {
        var (id, data) = _objects.TargetData;
        var tt = id.IsValid
            ? data.Valid
                ? Loc.T("Apply the current NPC appearance to your current target.\nHold Control to only apply gear.\nHold Shift to only apply customizations.")
                : Loc.T("The current target can not be manipulated.")
            : Loc.T("No valid target selected.");
        if (!ImUtf8.ButtonEx(Loc.T("Apply to Target"), tt, Vector2.Zero, !data.Valid))
            return;

        if (_state.GetOrCreate(id, data.Objects[0], out var state))
        {
            var design = _converter.Convert(ToDesignData(), new StateMaterialManager(), ApplicationRules.NpcFromModifiers());
            _state.ApplyDesign(state, design, ApplySettings.Manual with { IsFinal = true });
        }
    }


    private void DrawAppearanceInfo()
    {
        using var h = DesignPanelFlag.AppearanceDetails.Header(_config);
        if (!h)
            return;

        using var table = ImUtf8.Table("Details"u8, 2);
        if (!table)
            return;

        using var style = ImRaii.PushStyle(ImGuiStyleVar.ButtonTextAlign, new Vector2(0, 0.5f));
        ImUtf8.TableSetupColumn(Loc.T("Type"), ImGuiTableColumnFlags.WidthFixed, ImGui.CalcTextSize("Last Update Datem").X);
        ImUtf8.TableSetupColumn(Loc.T("Data"), ImGuiTableColumnFlags.WidthStretch);

        var selection = _selector.Selection;
        CopyButton(Loc.U8("NPC Name"), selection.Name);
        CopyButton(Loc.U8("NPC ID"),   selection.Id.Id.ToString());
        ImGuiUtil.DrawFrameColumn(Loc.T("NPC Type"));
        ImGui.TableNextColumn();
        var width = ImGui.GetContentRegionAvail().X;
        ImGuiUtil.DrawTextButton(selection.Kind is ObjectKind.BattleNpc ? Loc.T("Battle NPC") : Loc.T("Event NPC"), new Vector2(width, 0),
            ImGui.GetColorU32(ImGuiCol.FrameBg));

        ImUtf8.DrawFrameColumn(Loc.T("Color"));
        var color     = _favorites.GetColor(selection);
        var colorName = color.Length == 0 ? DesignColors.AutomaticName : color;
        ImGui.TableNextColumn();
        if (_colorCombo.Draw("##colorCombo", colorName,
                Loc.T("Associate a color with this NPC appearance.\n")
              + Loc.T("Right-Click to revert to automatic coloring.\n")
              + Loc.T("Hold Control and scroll the mousewheel to scroll."),
                width - ImGui.GetStyle().ItemSpacing.X - ImGui.GetFrameHeight(), ImGui.GetTextLineHeight())
         && _colorCombo.CurrentSelection != null)
        {
            color = _colorCombo.CurrentSelection is DesignColors.AutomaticName ? string.Empty : _colorCombo.CurrentSelection;
            _favorites.SetColor(selection, color);
        }

        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            _favorites.SetColor(selection, string.Empty);
            color = string.Empty;
        }

        if (_colors.TryGetValue(color, out var currentColor))
        {
            ImGui.SameLine();
            if (DesignColorUi.DrawColorButton(Loc.F("Color associated with {0}", color), currentColor, out var newColor))
                _colors.SetColor(color, newColor);
        }
        else if (color.Length != 0)
        {
            ImGui.SameLine();
            var       size = new Vector2(ImGui.GetFrameHeight());
            using var font = ImRaii.PushFont(UiBuilder.IconFont);
            ImGuiUtil.DrawTextButton(FontAwesomeIcon.ExclamationCircle.ToIconString(), size, 0, _colors.MissingColor);
            ImUtf8.HoverTooltip(Loc.T("The color associated with this design does not exist."));
        }

        return;

        static void CopyButton(ReadOnlySpan<byte> label, string text)
        {
            ImUtf8.DrawFrameColumn(label);
            ImGui.TableNextColumn();
            if (ImUtf8.Button(text, new Vector2(ImGui.GetContentRegionAvail().X, 0)))
                ImUtf8.SetClipboardText(text);
            ImUtf8.HoverTooltip(Loc.T("Click to copy to clipboard."));
        }
    }

    private sealed class ExportToClipboardButton(NpcPanel panel) : Button
    {
        protected override string Description
            => Loc.T("Copy the current NPCs appearance to your clipboard.\nHold Control to disable applying of customizations for the copied design.\nHold Shift to disable applying of gear for the copied design.");

        protected override FontAwesomeIcon Icon
            => FontAwesomeIcon.Copy;

        public override bool Visible
            => panel._selector.HasSelection;

        protected override void OnClick()
        {
            try
            {
                var data = panel.ToDesignData();
                var text = panel._converter.ShareBase64(data, new StateMaterialManager(), ApplicationRules.NpcFromModifiers());
                ImGui.SetClipboardText(text);
            }
            catch (Exception ex)
            {
                Glamourer.Messager.NotificationMessage(ex, Loc.F("Could not copy {0}'s data to clipboard.", panel._selector.Selection.Name),
                    Loc.F("Could not copy data from NPC appearance {0} {1} to clipboard", panel._selector.Selection.Kind, panel._selector.Selection.Id.Id),
                    NotificationType.Error);
            }
        }
    }

    private sealed class SaveAsDesignButton(NpcPanel panel) : Button
    {
        protected override string Description
            => Loc.T("Save this NPCs appearance as a design.\nHold Control to disable applying of customizations for the saved design.\nHold Shift to disable applying of gear for the saved design.");

        protected override FontAwesomeIcon Icon
            => FontAwesomeIcon.Save;

        public override bool Visible
            => panel._selector.HasSelection;

        protected override void OnClick()
        {
            ImGui.OpenPopup("Save as Design");
            panel._newName = panel._selector.Selection.Name;
            var data = panel.ToDesignData();
            panel._newDesign = panel._converter.Convert(data, new StateMaterialManager(), ApplicationRules.NpcFromModifiers());
        }
    }
}
