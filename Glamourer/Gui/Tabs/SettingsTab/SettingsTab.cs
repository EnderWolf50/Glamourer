using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Keys;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using Dalamud.Plugin.Services;
using Glamourer.Automation;
using Glamourer.Designs;
using Glamourer.Gui.Tabs.DesignTab;
using Glamourer.Interop;
using Glamourer.Interop.PalettePlus;
using Glamourer.Services;
using OtterGui;
using OtterGui.Filesystem;
using OtterGui.Raii;
using OtterGui.Text;
using OtterGui.Widgets;

namespace Glamourer.Gui.Tabs.SettingsTab;

public class SettingsTab(
    Configuration config,
    DesignFileSystemSelector selector,
    ContextMenuService contextMenuService,
    IUiBuilder uiBuilder,
    GlamourerChangelog changelog,
    IKeyState keys,
    DesignColorUi designColorUi,
    PaletteImport paletteImport,
    CollectionOverrideDrawer overrides,
    CodeDrawer codeDrawer,
    Glamourer glamourer,
    AutoDesignApplier autoDesignApplier,
    PcpService pcpService)
    : ITab
{
    private readonly VirtualKey[] _validKeys = keys.GetValidVirtualKeys().Prepend(VirtualKey.NO_KEY).ToArray();

    public ReadOnlySpan<byte> Label
        => Loc.U8Label("Settings");

    public void DrawContent()
    {
        using var child = ImUtf8.Child("MainWindowChild"u8, default);
        if (!child)
            return;

        Checkbox(Loc.T("Enable Auto Designs"),
            Loc.T("Enable the application of designs associated to characters in the Automation tab to be applied automatically."),
            config.EnableAutoDesigns, v =>
            {
                config.EnableAutoDesigns = v;
                autoDesignApplier.OnEnableAutoDesignsChanged(v);
            });
        ImGui.NewLine();
        ImGui.NewLine();
        ImGui.NewLine();
        ImGui.NewLine();

        using (ImUtf8.Child("SettingsChild"u8, default))
        {
            DrawBehaviorSettings();
            DrawDesignDefaultSettings();
            DrawInterfaceSettings();
            DrawColorSettings();
            overrides.Draw();
            codeDrawer.Draw();
        }

        MainWindow.DrawSupportButtons(glamourer, changelog.Changelog);
    }

    private void DrawBehaviorSettings()
    {
        if (!ImUtf8.CollapsingHeader(Loc.T("Glamourer Behavior")))
            return;

        Checkbox(Loc.T("Always Apply Entire Weapon for Mainhand"),
            Loc.T("When manually applying a mainhand item, will also apply a corresponding offhand and potentially gauntlets for certain fist weapons."),
            config.ChangeEntireItem, v => config.ChangeEntireItem = v);
        Checkbox(Loc.T("Use Replacement Gear for Gear Unavailable to Your Race or Gender"),
            Loc.T("Use different gender- and race-appropriate models as a substitute when detecting certain items not available for a characters current gender and race."),
            config.UseRestrictedGearProtection, v => config.UseRestrictedGearProtection = v);
        Checkbox(Loc.T("Do Not Apply Unobtained Items in Automation"),
            Loc.T("Enable this if you want automatically applied designs to only consider items and customizations you have actually unlocked once, and skip those you have not."),
            config.UnlockedItemMode, v => config.UnlockedItemMode = v);
        Checkbox(Loc.T("Respect Manual Changes When Editing Automation"),
            Loc.T("Whether changing any currently active automation group will respect manual changes to the character before re-applying the changed automation or not."),
            config.RespectManualOnAutomationUpdate, v => config.RespectManualOnAutomationUpdate = v);
        Checkbox(Loc.T("Enable Festival Easter-Eggs"),
            Loc.T("Glamourer may do some fun things on specific dates. Disable this if you do not want your experience disrupted by this."),
            config.DisableFestivals == 0, v => config.DisableFestivals = v ? (byte)0 : (byte)2);
        Checkbox(Loc.T("Auto-Reload Gear"),
            Loc.T("Automatically reload equipment pieces on your own character when changing any mod options in Penumbra in their associated collection."),
            config.AutoRedrawEquipOnChanges, v => config.AutoRedrawEquipOnChanges = v);
        Checkbox(Loc.T("Attach to PCP-Handling"),
            Loc.T("Add the actor's glamourer state when a PCP is created by Penumbra, and create a design and apply it if possible when a PCP is installed by Penumbra."),
            config.AttachToPcp, pcpService.Set);
        var active = config.DeleteDesignModifier.IsActive();
        ImGui.SameLine();
        if (ImUtf8.ButtonEx(Loc.T("Delete all PCP Designs"), Loc.T("Deletes all designs tagged with 'PCP' from the design list."), disabled: !active))
            pcpService.CleanPcpDesigns();
        if (!active)
            ImUtf8.HoverTooltip(ImGuiHoveredFlags.AllowWhenDisabled, Loc.F("\nHold {0} while clicking.", config.DeleteDesignModifier));
        Checkbox(Loc.T("Revert Manual Changes on Zone Change"),
            Loc.T("Restores the old behaviour of reverting your character to its game or automation base whenever you change the zone."),
            config.RevertManualChangesOnZoneChange, v => config.RevertManualChangesOnZoneChange = v);
        PaletteImportButton();
        Checkbox(Loc.T("Always Apply Associated Mods"),
            Loc.T("Whenever a design is applied to a character (including via automation), Glamourer will try to apply its associated mod settings to the collection currently associated with that character, if it is available.\n\n")
          + Loc.T("Glamourer will NOT revert these applied settings automatically. This may mess up your collection and configuration.\n\n")
          + Loc.T("If you enable this setting, you are aware that any resulting misconfiguration is your own fault."),
            config.AlwaysApplyAssociatedMods, v => config.AlwaysApplyAssociatedMods = v);
        Checkbox(Loc.T("Use Temporary Mod Settings"),
            Loc.T("Apply all settings as temporary settings so they will be reset when Glamourer or the game shut down."),
            config.UseTemporarySettings,
            v => config.UseTemporarySettings = v);
        Checkbox(Loc.T("Prevent Random Design Repeats"),
            Loc.T("When using random designs, prevent the same design from being chosen twice in a row."),
            config.PreventRandomRepeats, v => config.PreventRandomRepeats = v);
        ImGui.NewLine();
    }

    private void DrawDesignDefaultSettings()
    {
        if (!ImUtf8.CollapsingHeader(Loc.T("Design Defaults")))
            return;

        Checkbox(Loc.T("Locked Designs"), Loc.T("Newly created designs will be locked to prevent unintended changes."),
            config.DefaultDesignSettings.Locked, v => config.DefaultDesignSettings.Locked = v);
        Checkbox(Loc.T("Show in Quick Design Bar"), Loc.T("Newly created designs will be shown in the quick design bar by default."),
            config.DefaultDesignSettings.ShowQuickDesignBar, v => config.DefaultDesignSettings.ShowQuickDesignBar = v);
        Checkbox(Loc.T("Reset Advanced Dyes"), Loc.T("Newly created designs will be configured to reset advanced dyes on application by default."),
            config.DefaultDesignSettings.ResetAdvancedDyes, v => config.DefaultDesignSettings.ResetAdvancedDyes = v);
        Checkbox(Loc.T("Always Force Redraw"), Loc.T("Newly created designs will be configured to force character redraws on application by default."),
            config.DefaultDesignSettings.AlwaysForceRedrawing, v => config.DefaultDesignSettings.AlwaysForceRedrawing = v);
        Checkbox(Loc.T("Reset Temporary Settings"),
            Loc.T("Newly created designs will be configured to clear all advanced settings applied by Glamourer to the collection by default."),
            config.DefaultDesignSettings.ResetTemporarySettings, v => config.DefaultDesignSettings.ResetTemporarySettings = v);

        var tmp = config.PcpFolder;
        ImGui.SetNextItemWidth(0.4f * ImGui.GetContentRegionAvail().X);
        if (ImUtf8.InputText("##pcpFolder"u8, ref tmp))
            config.PcpFolder = tmp;

        if (ImGui.IsItemDeactivatedAfterEdit())
            config.Save();

        ImGuiUtil.LabeledHelpMarker(Loc.T("Default PCP Organizational Folder"),
            Loc.T("The folder any designs created due to penumbra character packs are moved to on creation.\nLeave blank to import into Root."));

        tmp = config.PcpColor;
        ImGui.SetNextItemWidth(0.4f * ImGui.GetContentRegionAvail().X);
        if (ImUtf8.InputText("##pcpColor"u8, ref tmp))
            config.PcpColor = tmp;

        if (ImGui.IsItemDeactivatedAfterEdit())
            config.Save();

        ImGuiUtil.LabeledHelpMarker(Loc.T("Default PCP Design Color"),
            Loc.T("The name of the color group any designs created due to penumbra character packs are assigned.\nLeave blank for no specific color assignment."));
    }

    private void DrawInterfaceSettings()
    {
        if (!ImUtf8.CollapsingHeader(Loc.T("Interface")))
            return;

        EphemeralCheckbox(Loc.T("Show Quick Design Bar"),
            Loc.T("Show a bar separate from the main window that allows you to quickly apply designs or revert your character and target."),
            config.Ephemeral.ShowDesignQuickBar, v => config.Ephemeral.ShowDesignQuickBar = v);
        EphemeralCheckbox(Loc.T("Lock Quick Design Bar"), Loc.T("Prevent the quick design bar from being moved and lock it in place."),
            config.Ephemeral.LockDesignQuickBar,
            v => config.Ephemeral.LockDesignQuickBar = v);
        if (Widget.ModifiableKeySelector(Loc.T("Hotkey to Toggle Quick Design Bar"), Loc.T("Set a hotkey that opens or closes the quick design bar."),
                100 * ImGuiHelpers.GlobalScale,
                config.ToggleQuickDesignBar, v => config.ToggleQuickDesignBar = v, _validKeys))
            config.Save();

        Checkbox(Loc.T("Show Quick Design Bar in Main Window"),
            Loc.T("Show the quick design bar in the tab selection part of the main window, too."),
            config.ShowQuickBarInTabs, v => config.ShowQuickBarInTabs = v);
        DrawQuickDesignBoxes();

        ImGui.Dummy(Vector2.Zero);
        ImGui.Separator();
        ImGui.Dummy(Vector2.Zero);

        Checkbox(Loc.T("Enable Game Context Menus"), Loc.T("Whether to show a Try On via Glamourer button on context menus for equippable items."),
            config.EnableGameContextMenu,       v =>
            {
                config.EnableGameContextMenu = v;
                if (v)
                    contextMenuService.Enable();
                else
                    contextMenuService.Disable();
            });
        Checkbox(Loc.T("Show Window when UI is Hidden"), Loc.T("Whether to show Glamourer windows even when the games UI is hidden."),
            config.ShowWindowWhenUiHidden,          v =>
            {
                config.ShowWindowWhenUiHidden = v;
                uiBuilder.DisableUserUiHide   = v;
            });
        Checkbox(Loc.T("Hide Window in Cutscenes"),
            Loc.T("Whether the main Glamourer window should automatically be hidden when entering cutscenes or not."),
            config.HideWindowInCutscene,
            v =>
            {
                config.HideWindowInCutscene     = v;
                uiBuilder.DisableCutsceneUiHide = !v;
            });
        EphemeralCheckbox(Loc.T("Lock Main Window"), Loc.T("Prevent the main window from being moved and lock it in place."),
            config.Ephemeral.LockMainWindow,
            v => config.Ephemeral.LockMainWindow = v);
        Checkbox(Loc.T("Open Main Window at Game Start"), Loc.T("Whether the main Glamourer window should be open or closed after launching the game."),
            config.OpenWindowAtStart,                v => config.OpenWindowAtStart = v);
        ImGui.Dummy(Vector2.Zero);
        ImGui.Separator();
        ImGui.Dummy(Vector2.Zero);

        Checkbox(Loc.T("Smaller Equip Display"), Loc.T("Use single-line display without icons and small dye buttons instead of double-line display."),
            config.SmallEquip,              v => config.SmallEquip = v);
        DrawHeightUnitSettings();
        Checkbox(Loc.T("Show Application Checkboxes"),
            Loc.T("Show the application checkboxes in the Customization and Equipment panels of the design tab, instead of only showing them under Application Rules."),
            !config.HideApplyCheckmarks, v => config.HideApplyCheckmarks = !v);
        if (Widget.DoubleModifierSelector(Loc.T("Design Deletion Modifier"),
                Loc.T("A modifier you need to hold while clicking the Delete Design button for it to take effect."), 100 * ImGuiHelpers.GlobalScale,
                config.DeleteDesignModifier, v => config.DeleteDesignModifier = v))
            config.Save();
        if (Widget.DoubleModifierSelector(Loc.T("Incognito Modifier"),
                Loc.T("A modifier you need to hold while clicking the Incognito button for it to take effect."), 100 * ImGuiHelpers.GlobalScale,
                config.IncognitoModifier, v => config.IncognitoModifier = v))
            config.Save();
        DrawRenameSettings();
        Checkbox(Loc.T("Auto-Open Design Folders"),
            Loc.T("Have design folders open or closed as their default state after launching."), config.OpenFoldersByDefault,
            v => config.OpenFoldersByDefault = v);
        DrawFolderSortType();

        ImGui.NewLine();
        ImUtf8.Text(Loc.T("Show the following panels in their respective tabs:"));
        ImGui.Dummy(Vector2.Zero);
        DesignPanelFlagExtensions.DrawTable("##panelTable"u8, config.HideDesignPanel, config.AutoExpandDesignPanel, v =>
        {
            config.HideDesignPanel = v;
            config.Save();
        }, v =>
        {
            config.AutoExpandDesignPanel = v;
            config.Save();
        });


        ImGui.Dummy(Vector2.Zero);
        ImGui.Separator();
        ImGui.Dummy(Vector2.Zero);

        Checkbox(Loc.T("Allow Double-Clicking Designs to Apply"),
            Loc.T("Tries to apply a design to the current player character When double-clicking it in the design selector."),
            config.AllowDoubleClickToApply, v => config.AllowDoubleClickToApply = v);
        Checkbox(Loc.T("Show all Application Rule Checkboxes for Automation"),
            Loc.T("Show multiple separate application rule checkboxes for automated designs, instead of a single box for enabling or disabling."),
            config.ShowAllAutomatedApplicationRules, v => config.ShowAllAutomatedApplicationRules = v);
        Checkbox(Loc.T("Show Unobtained Item Warnings"),
            Loc.T("Show information whether you have unlocked all items and customizations in your automated design or not."),
            config.ShowUnlockedItemWarnings, v => config.ShowUnlockedItemWarnings = v);
        Checkbox(Loc.T("Show Color Display Config"), Loc.T("Show the Color Display configuration options in the Advanced Customization panels."),
            config.ShowColorConfig,             v => config.ShowColorConfig = v);
        Checkbox(Loc.T("Show Palette+ Import Button"),
            Loc.T("Show the import button that allows you to import Palette+ palettes onto a design in the Advanced Customization options section for designs."),
            config.ShowPalettePlusImport, v => config.ShowPalettePlusImport = v);
        using (ImRaii.PushId(1))
        {
            PaletteImportButton();
        }

        Checkbox(Loc.T("Keep Advanced Dye Window Attached"),
            Loc.T("Keeps the advanced dye window expansion attached to the main window, or makes it freely movable."),
            config.KeepAdvancedDyesAttached, v => config.KeepAdvancedDyesAttached = v);

        Checkbox(Loc.T("Debug Mode"), Loc.T("Show the debug tab. Only useful for debugging or advanced use. Not recommended in general."),
            config.DebugMode,
            v => config.DebugMode = v);
        ImGui.NewLine();
    }

    private void DrawQuickDesignBoxes()
    {
        var showAuto   = config.EnableAutoDesigns;
        var numColumns = 9 - (showAuto ? 0 : 2) - (config.UseTemporarySettings ? 0 : 1);
        ImGui.NewLine();
        ImUtf8.Text(Loc.T("Show the Following Buttons in the Quick Design Bar:"));
        ImGui.Dummy(Vector2.Zero);
        using var table = ImUtf8.Table("##tableQdb"u8, numColumns,
            ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders | ImGuiTableFlags.NoHostExtendX);
        if (!table)
            return;

        ReadOnlySpan<(string, bool, QdbButtons)> columns =
        [
            ("Apply Design", true, QdbButtons.ApplyDesign),
            ("Revert All", true, QdbButtons.RevertAll),
            ("Revert to Auto", showAuto, QdbButtons.RevertAutomation),
            ("Reapply Auto", showAuto, QdbButtons.ReapplyAutomation),
            ("Revert Equip", true, QdbButtons.RevertEquip),
            ("Revert Customize", true, QdbButtons.RevertCustomize),
            ("Revert Advanced Customization", true, QdbButtons.RevertAdvancedCustomization),
            ("Revert Advanced Dyes", true, QdbButtons.RevertAdvancedDyes),
            ("Reset Settings", config.UseTemporarySettings, QdbButtons.ResetSettings),
        ];

        for (var i = 0; i < columns.Length; ++i)
        {
            if (!columns[i].Item2)
                continue;

            ImGui.TableNextColumn();
            ImUtf8.TableHeader(Loc.T(columns[i].Item1));
        }

        for (var i = 0; i < columns.Length; ++i)
        {
            if (!columns[i].Item2)
                continue;

            var       flag = columns[i].Item3;
            using var id   = ImUtf8.PushId((int)flag);
            ImGui.TableNextColumn();
            var offset = (ImGui.GetContentRegionAvail().X - ImGui.GetFrameHeight()) / 2;
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + offset);
            var value = config.QdbButtons.HasFlag(flag);
            if (!ImUtf8.Checkbox(""u8, ref value))
                continue;

            var buttons = value ? config.QdbButtons | flag : config.QdbButtons & ~flag;
            if (buttons == config.QdbButtons)
                continue;

            config.QdbButtons = buttons;
            config.Save();
        }
    }

    private void PaletteImportButton()
    {
        if (!config.ShowPalettePlusImport)
            return;

        ImGui.SameLine();
        if (ImUtf8.Button(Loc.T("Import Palette+ to Designs")))
            paletteImport.ImportDesigns();
        ImUtf8.HoverTooltip(
            Loc.F("Import all existing Palettes from your Palette+ Config into Designs at PalettePlus/[Name] if these do not exist. Existing Palettes are:\n\n\t - {0}", string.Join("\n\t - ", paletteImport.Data.Keys)));
    }

    /// <summary> Draw the entire Color subsection. </summary>
    private void DrawColorSettings()
    {
        if (!ImUtf8.CollapsingHeader(Loc.T("Colors")))
            return;

        using (var tree = ImUtf8.TreeNode(Loc.T("Custom Design Colors")))
        {
            if (tree)
                designColorUi.Draw();
        }

        using (var tree = ImUtf8.TreeNode(Loc.T("Color Settings")))
        {
            if (tree)
                foreach (var color in Enum.GetValues<ColorId>())
                {
                    var (defaultColor, name, description) = color.Data();
                    var currentColor = config.Colors.GetValueOrDefault(color, defaultColor);
                    if (Widget.ColorPicker(name, description, currentColor, c => config.Colors[color] = c, defaultColor))
                        config.Save();
                }
        }

        ImGui.NewLine();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    private void Checkbox(ReadOnlySpan<char> label, ReadOnlySpan<char> tooltip, bool current, Action<bool> setter)
    {
        using var id  = ImUtf8.PushId(label);
        var       tmp = current;
        if (ImUtf8.Checkbox(""u8, ref tmp) && tmp != current)
        {
            setter(tmp);
            config.Save();
        }

        ImGui.SameLine();
        ImUtf8.LabeledHelpMarker(label, tooltip);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    private void EphemeralCheckbox(ReadOnlySpan<char> label, ReadOnlySpan<char> tooltip, bool current, Action<bool> setter)
    {
        using var id  = ImUtf8.PushId(label);
        var       tmp = current;
        if (ImUtf8.Checkbox(""u8, ref tmp) && tmp != current)
        {
            setter(tmp);
            config.Ephemeral.Save();
        }

        ImGui.SameLine();
        ImUtf8.LabeledHelpMarker(label, tooltip);
    }

    /// <summary> Different supported sort modes as a combo. </summary>
    private void DrawFolderSortType()
    {
        var sortMode = config.SortMode;
        ImGui.SetNextItemWidth(300 * ImGuiHelpers.GlobalScale);
        using (var combo = ImUtf8.Combo("##sortMode"u8, SortModeName(sortMode)))
        {
            if (combo)
                foreach (var val in Configuration.Constants.ValidSortModes)
                {
                    if (ImUtf8.Selectable(SortModeName(val), val.GetType() == sortMode.GetType()) && val.GetType() != sortMode.GetType())
                    {
                        config.SortMode = val;
                        selector.SetFilterDirty();
                        config.Save();
                    }

                    ImUtf8.HoverTooltip(SortModeDescription(val));
                }
        }

        ImUtf8.LabeledHelpMarker(Loc.T("Sort Mode"), Loc.T("Choose the sort mode for the mod selector in the designs tab."));
    }

    // OtterGui's own sort modes name and describe themselves in English; translate them where drawn.
    private static ReadOnlySpan<byte> SortModeName(ISortMode<Design> mode)
        => Encoding.UTF8.GetString(mode.Name) switch
        {
            "Folders First"              => Loc.U8("Folders First"),
            "Lexicographical"            => Loc.U8("Lexicographical"),
            "Folders First (Inverted)"   => Loc.U8("Folders First (Inverted)"),
            "Lexicographical (Inverted)" => Loc.U8("Lexicographical (Inverted)"),
            "Folders Last"               => Loc.U8("Folders Last"),
            "Folders Last (Inverted)"    => Loc.U8("Folders Last (Inverted)"),
            "Internal Order"             => Loc.U8("Internal Order"),
            "Internal Order (Inverted)"  => Loc.U8("Internal Order (Inverted)"),
            _                            => mode.Name,
        };

    private static ReadOnlySpan<byte> SortModeDescription(ISortMode<Design> mode)
        => Encoding.UTF8.GetString(mode.Name) switch
        {
            "Folders First"              => Loc.U8("In each folder, sort all subfolders lexicographically, then sort all leaves lexicographically."),
            "Lexicographical"            => Loc.U8("In each folder, sort all children lexicographically."),
            "Folders First (Inverted)"   => Loc.U8("In each folder, sort all subfolders in inverse lexicographical order, then sort all leaves in inverse lexicographical order."),
            "Lexicographical (Inverted)" => Loc.U8("In each folder, sort all children in inverse lexicographical order."),
            "Folders Last"               => Loc.U8("In each folder, sort all leaves lexicographically, then sort all subfolders lexicographically."),
            "Folders Last (Inverted)"    => Loc.U8("In each folder, sort all leaves in inverse lexicographical order, then sort all subfolders in inverse lexicographical order."),
            "Internal Order"             => Loc.U8("In each folder, sort all children in order of their identifiers (i.e. in order of their creation in the filesystem)."),
            "Internal Order (Inverted)"  => Loc.U8("In each folder, sort all children in inverse order of their identifiers (i.e. in inverse order of their creation in the filesystem)."),
            _                            => mode.Description,
        };

    private void DrawRenameSettings()
    {
        ImGui.SetNextItemWidth(300 * ImGuiHelpers.GlobalScale);
        using (var combo = ImUtf8.Combo("##renameSettings"u8, config.ShowRename.GetData().Name))
        {
            if (combo)
                foreach (var value in Enum.GetValues<RenameField>())
                {
                    var (name, desc) = value.GetData();
                    if (ImGui.Selectable(name, config.ShowRename == value))
                    {
                        config.ShowRename = value;
                        selector.SetRenameSearchPath(value);
                        config.Save();
                    }

                    ImUtf8.HoverTooltip(desc);
                }
        }

        ImGui.SameLine();
        var tt =
            Loc.T("Select which of the two renaming input fields are visible when opening the right-click context menu of a design in the design selector.");
        ImGuiComponents.HelpMarker(tt);
        ImGui.SameLine();
        ImUtf8.Text(Loc.T("Rename Fields in Design Context Menu"));
        ImUtf8.HoverTooltip(tt);
    }

    private void DrawHeightUnitSettings()
    {
        ImGui.SetNextItemWidth(300 * ImGuiHelpers.GlobalScale);
        using (var combo = ImUtf8.Combo("##heightUnit"u8, HeightDisplayTypeName(config.HeightDisplayType)))
        {
            if (combo)
                foreach (var type in Enum.GetValues<HeightDisplayType>())
                {
                    if (ImUtf8.Selectable(HeightDisplayTypeName(type), type == config.HeightDisplayType) && type != config.HeightDisplayType)
                    {
                        config.HeightDisplayType = type;
                        config.Save();
                    }
                }
        }

        ImGui.SameLine();
        var tt = Loc.T("Select how to display the height of characters in real-world units, if at all.");
        ImGuiComponents.HelpMarker(tt);
        ImGui.SameLine();
        ImUtf8.Text(Loc.T("Character Height Display Type"));
        ImUtf8.HoverTooltip(tt);
    }

    private static ReadOnlySpan<byte> HeightDisplayTypeName(HeightDisplayType type)
        => type switch
        {
            HeightDisplayType.None        => Loc.U8("Do Not Display"),
            HeightDisplayType.Centimetre  => Loc.U8("Centimetres (000.0 cm)"),
            HeightDisplayType.Metre       => Loc.U8("Metres (0.00 m)"),
            HeightDisplayType.Wrong       => Loc.U8("Inches (00.0 in)"),
            HeightDisplayType.WrongFoot   => Loc.U8("Feet (0'00'')"),
            HeightDisplayType.Corgi       => Loc.U8("Corgis (0.0 Corgis)"),
            HeightDisplayType.OlympicPool => Loc.U8("Olympic-size swimming Pools (0.000 Pools)"),
            _                             => ""u8,
        };
}
