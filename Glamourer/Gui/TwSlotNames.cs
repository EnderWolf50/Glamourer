using Dalamud.Game.ClientState.Objects.Enums;
using Glamourer.Interop.Material;
using Glamourer.Services;
using Penumbra.GameData.Actors;
using Penumbra.GameData.Enums;
using Penumbra.GameData.Interop;
using Penumbra.GameData.Structs;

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

    public static string ToTwName(this FullEquipType type)
        => type switch
        {
            FullEquipType.Head            => EquipSlot.Head.ToTwName(),
            FullEquipType.Body            => EquipSlot.Body.ToTwName(),
            FullEquipType.Hands           => EquipSlot.Hands.ToTwName(),
            FullEquipType.Legs            => EquipSlot.Legs.ToTwName(),
            FullEquipType.Feet            => EquipSlot.Feet.ToTwName(),
            FullEquipType.Ears            => EquipSlot.Ears.ToTwName(),
            FullEquipType.Neck            => EquipSlot.Neck.ToTwName(),
            FullEquipType.Wrists          => EquipSlot.Wrists.ToTwName(),
            FullEquipType.Finger          => Loc.T("Ring"),
            FullEquipType.Fists           => Loc.T("Fist Weapon"),
            FullEquipType.FistsOff        => Loc.T("Fist Weapon (Offhand)"),
            FullEquipType.Sword           => Loc.T("Sword"),
            FullEquipType.Axe             => Loc.T("Axe"),
            FullEquipType.Bow             => Loc.T("Bow"),
            FullEquipType.BowOff          => Loc.T("Quiver"),
            FullEquipType.Lance           => Loc.T("Lance"),
            FullEquipType.Staff           => Loc.T("Staff"),
            FullEquipType.Wand            => Loc.T("Mace"),
            FullEquipType.Book            => Loc.T("Book"),
            FullEquipType.Daggers         => Loc.T("Dagger"),
            FullEquipType.DaggersOff      => Loc.T("Dagger (Offhand)"),
            FullEquipType.Broadsword      => Loc.T("Broadsword"),
            FullEquipType.Gun             => Loc.T("Gun"),
            FullEquipType.GunOff          => Loc.T("Aetherotransformer"),
            FullEquipType.Orrery          => Loc.T("Orrery"),
            FullEquipType.OrreryOff       => Loc.T("Card Holder"),
            FullEquipType.Katana          => Loc.T("Katana"),
            FullEquipType.KatanaOff       => Loc.T("Sheathe"),
            FullEquipType.Rapier          => Loc.T("Rapier"),
            FullEquipType.RapierOff       => Loc.T("Focus"),
            FullEquipType.Cane            => Loc.T("Cane"),
            FullEquipType.Gunblade        => Loc.T("Gunblade"),
            FullEquipType.Glaives         => Loc.T("Glaive"),
            FullEquipType.GlaivesOff      => Loc.T("Glaive (Offhand)"),
            FullEquipType.Scythe          => Loc.T("Scythe"),
            FullEquipType.Nouliths        => Loc.T("Nouliths"),
            FullEquipType.Shield          => Loc.T("Shield"),
            FullEquipType.Saw             => Loc.T("Saw"),
            FullEquipType.CrossPeinHammer => Loc.T("Cross Pein Hammer"),
            FullEquipType.RaisingHammer   => Loc.T("Raising Hammer"),
            FullEquipType.LapidaryHammer  => Loc.T("Lapidary Hammer"),
            FullEquipType.Knife           => Loc.T("Round Knife"),
            FullEquipType.Needle          => Loc.T("Needle"),
            FullEquipType.Alembic         => Loc.T("Alembic"),
            FullEquipType.Frypan          => Loc.T("Frypan"),
            FullEquipType.Pickaxe         => Loc.T("Pickaxe"),
            FullEquipType.Hatchet         => Loc.T("Hatchet"),
            FullEquipType.FishingRod      => Loc.T("Fishing Rod"),
            FullEquipType.ClawHammer      => Loc.T("Clawhammer"),
            FullEquipType.File            => Loc.T("File"),
            FullEquipType.Pliers          => Loc.T("Pliers"),
            FullEquipType.GrindingWheel   => Loc.T("Grinding Wheel"),
            FullEquipType.Awl             => Loc.T("Awl"),
            FullEquipType.SpinningWheel   => Loc.T("Spinning Wheel"),
            FullEquipType.Mortar          => Loc.T("Mortar"),
            FullEquipType.CulinaryKnife   => Loc.T("Culinary Knife"),
            FullEquipType.Sledgehammer    => Loc.T("Sledgehammer"),
            FullEquipType.GardenScythe    => Loc.T("Garden Scythe"),
            FullEquipType.Gig             => Loc.T("Gig"),
            FullEquipType.Brush           => Loc.T("Brush"),
            FullEquipType.Palette         => Loc.T("Palette"),
            FullEquipType.Twinfangs       => Loc.T("Twinfangs"),
            FullEquipType.TwinfangsOff    => Loc.T("Twinfangs (Offhand)"),
            FullEquipType.Whip            => Loc.T("Whip"),
            FullEquipType.Glasses         => BonusItemFlag.Glasses.ToTwName(),
            FullEquipType.UnknownMainhand => EquipSlot.MainHand.ToTwName(),
            FullEquipType.UnknownOffhand  => EquipSlot.OffHand.ToTwName(),
            _                             => Loc.T("Unknown"),
        };

    public static string ToTwName(this ObjectKind kind)
        => kind switch
        {
            ObjectKind.None      => Loc.T("Unknown"),
            ObjectKind.BattleNpc => Loc.T("Battle NPC"),
            ObjectKind.EventNpc  => Loc.T("Event NPC"),
            ObjectKind.MountType => Loc.T("Mount"),
            ObjectKind.Companion => Loc.T("Companion"),
            ObjectKind.Ornament  => Loc.T("Accessory"),
            _                    => kind.ToName(),
        };

    public static string ToTwName(this Race race)
        => race switch
        {
            Race.Hyur     => Loc.T("Hyur"),
            Race.Elezen   => Loc.T("Elezen"),
            Race.Lalafell => Loc.T("Lalafell"),
            Race.Miqote   => Loc.T("Miqo'te"),
            Race.Roegadyn => Loc.T("Roegadyn"),
            Race.AuRa     => Loc.T("Au Ra"),
            Race.Hrothgar => Loc.T("Hrothgar"),
            Race.Viera    => Loc.T("Viera"),
            _             => Loc.T("Unknown"),
        };

    public static string ToTwName(this SubRace clan)
        => clan switch
        {
            SubRace.Midlander       => Loc.T("Midlander"),
            SubRace.Highlander      => Loc.T("Highlander"),
            SubRace.Wildwood        => Loc.T("Wildwood"),
            SubRace.Duskwight       => Loc.T("Duskwight"),
            SubRace.Plainsfolk      => Loc.T("Plainsfolk"),
            SubRace.Dunesfolk       => Loc.T("Dunesfolk"),
            SubRace.SeekerOfTheSun  => Loc.T("Seeker Of The Sun"),
            SubRace.KeeperOfTheMoon => Loc.T("Keeper Of The Moon"),
            SubRace.Seawolf         => Loc.T("Seawolf"),
            SubRace.Hellsguard      => Loc.T("Hellsguard"),
            SubRace.Raen            => Loc.T("Raen"),
            SubRace.Xaela           => Loc.T("Xaela"),
            SubRace.Helion          => Loc.T("Hellion"),
            SubRace.Lost            => Loc.T("Lost"),
            SubRace.Rava            => Loc.T("Rava"),
            SubRace.Veena           => Loc.T("Veena"),
            _                       => Loc.T("Unknown"),
        };

    public static string ToTwName(this Gender gender)
        => gender switch
        {
            Gender.Male      => Loc.T("Male"),
            Gender.Female    => Loc.T("Female"),
            Gender.MaleNpc   => Loc.T("Male (Child)"),
            Gender.FemaleNpc => Loc.T("Female (Child)"),
            _                => Loc.T("Unknown"),
        };

    // ItemManager's and Penumbra.GameData's placeholder items carry an English name; game items keep theirs.
    public static string ToTwName(this EquipItem item)
        => item.Name switch
        {
            ItemManager.Nothing         => Loc.T("Nothing"),
            ItemManager.SmallClothesNpc => Loc.T("Smallclothes (NPC)"),
            _                           => item.Name,
        };

    // MaterialValueIndex.SlotName, as drawn in the advanced dye slot combo.
    public static string ToTwSlotName(this MaterialValueIndex index)
    {
        var slot = index.ToEquipSlot();
        if (slot is not EquipSlot.Unknown)
            return slot.ToTwName();

        if (index.DrawObject is MaterialValueIndex.DrawObjectType.Human && index.SlotIndex is 16)
            return BonusItemFlag.Glasses.ToTwName();

        return Loc.T("Unknown");
    }

    // MaterialValueIndex.ToString, as drawn in a design's advanced dye rows.
    public static string ToTwLabel(this MaterialValueIndex index)
    {
        if (index.DrawObject is MaterialValueIndex.DrawObjectType.Invalid)
            return Loc.T("Invalid");

        var slot = index switch
        {
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: < 10 } => ((uint)index.SlotIndex).ToEquipSlot().ToTwName(),
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: 10 } => Loc.T("Hair"),
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: 11 } => Loc.T("Face"),
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: 12 } => Loc.T("Tail / Ear"),
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: 13 } => Loc.T("Connectors"),
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: 16 } => BonusItemFlag.Glasses.ToTwName(),
            { DrawObject: MaterialValueIndex.DrawObjectType.Human, SlotIndex: 17 } => BonusItemFlag.UnkSlot.ToTwName(),
            { DrawObject: MaterialValueIndex.DrawObjectType.Mainhand, SlotIndex: 0 } => EquipSlot.MainHand.ToTwName(),
            { DrawObject: MaterialValueIndex.DrawObjectType.Offhand, SlotIndex: 0 } => EquipSlot.OffHand.ToTwName(),
            _ => Loc.F("{0} Slot {1}", index.DrawObject, index.SlotIndex),
        };
        return Loc.F("{0} {1} {2}", slot, Loc.F("Material {0}", (char)(index.MaterialIndex + 'A')),
            Loc.F("Row {0}{1}", index.RowIndex / 2 + 1, (char)(index.RowIndex % 2 + 'A')));
    }
}
