using Penumbra.GameData.Enums;

namespace Glamourer.Gui;

// Penumbra.GameData names its slots in English; these give the names Glamourer draws a catalog entry.
internal static class TwSlotNames
{
    public static string ToTwName(this EquipSlot slot)
        => slot switch
        {
            EquipSlot.Head                         => Loc.T("Head"),
            EquipSlot.Hands                        => Loc.T("Hands"),
            EquipSlot.Legs                         => Loc.T("Legs"),
            EquipSlot.Feet                         => Loc.T("Feet"),
            EquipSlot.Body                         => Loc.T("Body"),
            EquipSlot.Ears                         => Loc.T("Earrings"),
            EquipSlot.Neck                         => Loc.T("Necklace"),
            EquipSlot.RFinger                      => Loc.T("Right Ring"),
            EquipSlot.LFinger                      => Loc.T("Left Ring"),
            EquipSlot.Wrists                       => Loc.T("Bracelets"),
            EquipSlot.MainHand or EquipSlot.BothHand => Loc.T("Primary Weapon"),
            EquipSlot.OffHand                      => Loc.T("Secondary Weapon"),
            _                                      => slot.ToName(),
        };

    public static string ToTwName(this BonusItemFlag slot)
        => slot switch
        {
            BonusItemFlag.Glasses => Loc.T("Glasses"),
            _                     => slot.ToName(),
        };
}
