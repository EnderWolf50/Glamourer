using Dalamud.Bindings.ImGui;

namespace Glamourer.Gui;

public enum ColorId
{
    NormalDesign,
    CustomizationDesign,
    StateDesign,
    EquipmentDesign,
    ActorAvailable,
    ActorUnavailable,
    FolderExpanded,
    FolderCollapsed,
    FolderLine,
    EnabledAutoSet,
    DisabledAutoSet,
    AutomationActorAvailable,
    AutomationActorUnavailable,
    HeaderButtons,
    FavoriteStarOn,
    FavoriteStarHovered,
    FavoriteStarOff,
    QuickDesignButton,
    QuickDesignFrame,
    QuickDesignBg,
    TriStateCheck,
    TriStateCross,
    TriStateNeutral,
    BattleNpc,
    EventNpc,
    ModdedItemMarker,
    ContainsItemsEnabled,
    ContainsItemsDisabled,
    AdvancedDyeActive,
}

public static class Colors
{
    public const uint SelectedRed = 0xFF2020D0;

    public static (uint DefaultColor, string Name, string Description) Data(this ColorId color)
        => color switch
        {
            // @formatter:off
            ColorId.NormalDesign               => (0xFFFFFFFF, Loc.T("Normal Design"),                      Loc.T("A design with no specific traits.")                                                                                                  ),
            ColorId.CustomizationDesign        => (0xFFC000C0, Loc.T("Customization Design"),               Loc.T("A design that only changes customizations on a character.")                                                                          ),
            ColorId.StateDesign                => (0xFF00C0C0, Loc.T("State Design"),                       Loc.T("A design that does not change equipment or customizations on a character.")                                                          ),
            ColorId.EquipmentDesign            => (0xFF00C000, Loc.T("Equipment Design"),                   Loc.T("A design that only changes equipment on a character.")                                                                               ),
            ColorId.ActorAvailable             => (0xFF18C018, Loc.T("Actor Available"),                    Loc.T("The header in the Actor tab panel if the currently selected actor exists in the game world at least once.")                          ),
            ColorId.ActorUnavailable           => (0xFF1818C0, Loc.T("Actor Unavailable"),                  Loc.T("The Header in the Actor tab panel if the currently selected actor does not exist in the game world.")                                ),
            ColorId.FolderExpanded             => (0xFFFFF0C0, Loc.T("Expanded Design Folder"),             Loc.T("A design folder that is currently expanded.")                                                                                        ),
            ColorId.FolderCollapsed            => (0xFFFFF0C0, Loc.T("Collapsed Design Folder"),            Loc.T("A design folder that is currently collapsed.")                                                                                       ),
            ColorId.FolderLine                 => (0xFFFFF0C0, Loc.T("Expanded Design Folder Line"),        Loc.T("The line signifying which descendants belong to an expanded design folder.")                                                         ),
            ColorId.EnabledAutoSet             => (0xFFA0F0A0, Loc.T("Enabled Automation Set"),             Loc.T("An automation set that is currently enabled. Only one set can be enabled for each identifier at once.")                              ),
            ColorId.DisabledAutoSet            => (0xFF808080, Loc.T("Disabled Automation Set"),            Loc.T("An automation set that is currently disabled.")                                                                                      ),
            ColorId.AutomationActorAvailable   => (0xFFFFFFFF, Loc.T("Automation Actor Available"),         Loc.T("A character associated with the given automated design set is currently visible.")                                                   ),
            ColorId.AutomationActorUnavailable => (0xFF808080, Loc.T("Automation Actor Unavailable"),       Loc.T("No character associated with the given automated design set is currently visible.")                                                  ),
            ColorId.HeaderButtons              => (0xFFFFF0C0, Loc.T("Header Buttons"),                     Loc.T("The text and border color of buttons in the header, like the Incognito toggle.")                                                     ),
            ColorId.FavoriteStarOn             => (0xFF40D0D0, Loc.T("Favored Item"),                       Loc.T("The color of the star for favored items and of the border in the unlock overview tab.")                                              ),
            ColorId.FavoriteStarHovered        => (0xFFD040D0, Loc.T("Favorite Star Hovered"),              Loc.T("The color of the star for favored items when it is hovered.")                                                                        ),
            ColorId.FavoriteStarOff            => (0x20808080, Loc.T("Favorite Star Outline"),              Loc.T("The color of the star for items that are not favored when it is not hovered.")                                                       ),
            ColorId.QuickDesignButton          => (0x900A0A0A, Loc.T("Quick Design Bar Button Background"), Loc.T("The color of button frames in the quick design bar.")                                                                                ),
            ColorId.QuickDesignFrame           => (0x90383838, Loc.T("Quick Design Bar Combo Background"),  Loc.T("The color of the combo background in the quick design bar.")                                                                         ),
            ColorId.QuickDesignBg              => (0x00F0F0F0, Loc.T("Quick Design Bar Window Background"), Loc.T("The color of the window background in the quick design bar.")                                                                        ),
            ColorId.TriStateCheck              => (0xFF00D000, Loc.T("Checkmark in Tri-State Checkboxes"),  Loc.T("The color of the checkmark indicating positive change in tri-state checkboxes.")                                                     ),
            ColorId.TriStateCross              => (0xFF0000D0, Loc.T("Cross in Tri-State Checkboxes"),      Loc.T("The color of the cross indicating negative change in tri-state checkboxes.")                                                         ),
            ColorId.TriStateNeutral            => (0xFFD0D0D0, Loc.T("Dot in Tri-State Checkboxes"),        Loc.T("The color of the dot indicating no change in tri-state checkboxes.")                                                                 ),
            ColorId.BattleNpc                  => (0xFFFFFFFF, Loc.T("Battle NPC in NPC Tab"),              Loc.T("The color of the names of battle NPCs in the NPC tab that do not have a more specific color assigned.")                              ),
            ColorId.EventNpc                   => (0xFFFFFFFF, Loc.T("Event NPC in NPC Tab"),               Loc.T("The color of the names of event NPCs in the NPC tab that do not have a more specific color assigned.")                               ),
            ColorId.ModdedItemMarker           => (0xFFFF20FF, Loc.T("Modded Item Marker"),                 Loc.T("The color of dot in the unlocks overview tab signaling that the item is modded in the currently selected Penumbra collection.")      ),
            ColorId.ContainsItemsEnabled       => (0xFFA0F0A0, Loc.T("Enabled Mod Contains Design Items"),  Loc.T("The color of enabled mods in the associated mod dropdown menu when they contain items used in this design.")                         ),
            ColorId.ContainsItemsDisabled      => (0x80A0F0A0, Loc.T("Disabled Mod Contains Design Items"), Loc.T("The color of disabled mods in the associated mod dropdown menu when they contain items used in this design.")                        ),
            ColorId.AdvancedDyeActive          => (0xFF58DDFF, Loc.T("Advanced Dyes Active"),               Loc.T("The highlight color for the advanced dye button and marker if any advanced dyes are active for this slot.")                          ),
            _                                  => (0x00000000, string.Empty,                         string.Empty                                                                                                                         ),
            // @formatter:on
        };

    private static IReadOnlyDictionary<ColorId, uint> _colors = new Dictionary<ColorId, uint>();

    /// <summary> Obtain the configured value for a color. </summary>
    public static uint Value(this ColorId color)
        => _colors.TryGetValue(color, out var value) ? value : color.Data().DefaultColor;

    /// <summary> Set the configurable colors dictionary to a value. </summary>
    public static void SetColors(Configuration config)
        => _colors = config.Colors;
}
