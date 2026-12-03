using Glamourer.GameData;
using Penumbra.GameData.Enums;

namespace Glamourer.Gui;

// Penumbra.GameData names customizations in English (ToDefaultName); these give the names Glamourer draws a catalog entry.
// The terms follow the Taiwan character creator (Lobby sheet).
internal static class TwCustomizeNames
{
    public static string ToTwName(this CustomizeIndex index)
        => index switch
        {
            CustomizeIndex.Race              => Loc.T("Race"),
            CustomizeIndex.Gender            => Loc.T("Gender"),
            CustomizeIndex.BodyType          => Loc.T("Body Type"),
            CustomizeIndex.Height            => Loc.T("Height"),
            CustomizeIndex.Clan              => Loc.T("Clan"),
            CustomizeIndex.Face              => Loc.T("Head Style"),
            CustomizeIndex.Hairstyle         => Loc.T("Hair Style"),
            CustomizeIndex.Highlights        => Loc.T("Enable Highlights"),
            CustomizeIndex.SkinColor         => Loc.T("Skin Color"),
            CustomizeIndex.EyeColorRight     => Loc.T("Right Eye"),
            CustomizeIndex.HairColor         => Loc.T("Hair Color"),
            CustomizeIndex.HighlightsColor   => Loc.T("Highlights Color"),
            CustomizeIndex.TattooColor       => Loc.T("Feature Color"),
            CustomizeIndex.Eyebrows          => Loc.T("Eyebrow Style"),
            CustomizeIndex.EyeColorLeft      => Loc.T("Left Eye"),
            CustomizeIndex.EyeShape          => Loc.T("Small Pupils"),
            CustomizeIndex.Nose              => Loc.T("Nose Style"),
            CustomizeIndex.Jaw               => Loc.T("Jaw Style"),
            CustomizeIndex.Mouth             => Loc.T("Mouth Style"),
            CustomizeIndex.MuscleMass        => Loc.T("Muscle Tone"),
            CustomizeIndex.TailShape         => Loc.T("Tail Shape"),
            CustomizeIndex.BustSize          => Loc.T("Bust Size"),
            CustomizeIndex.FacePaint         => Loc.T("Face Paint"),
            CustomizeIndex.FacePaintColor    => Loc.T("Face Paint Color"),
            CustomizeIndex.LipColor          => Loc.T("Lip Color"),
            CustomizeIndex.FacialFeature1    => Loc.F("Facial Feature {0}", 1),
            CustomizeIndex.FacialFeature2    => Loc.F("Facial Feature {0}", 2),
            CustomizeIndex.FacialFeature3    => Loc.F("Facial Feature {0}", 3),
            CustomizeIndex.FacialFeature4    => Loc.F("Facial Feature {0}", 4),
            CustomizeIndex.FacialFeature5    => Loc.F("Facial Feature {0}", 5),
            CustomizeIndex.FacialFeature6    => Loc.F("Facial Feature {0}", 6),
            CustomizeIndex.FacialFeature7    => Loc.F("Facial Feature {0}", 7),
            CustomizeIndex.LegacyTattoo      => Loc.T("Legacy Tattoo"),
            CustomizeIndex.SmallIris         => Loc.T("Small Iris"),
            CustomizeIndex.Lipstick          => Loc.T("Enable Lipstick"),
            CustomizeIndex.FacePaintReversed => Loc.T("Reverse Face Paint"),
            _                                => index.ToDefaultName(),
        };

    // A set's option name is the client's own menu name, or ToDefaultName where the menu has none; only the latter is translated.
    public static string TwOption(this CustomizeSet set, CustomizeIndex index)
    {
        var name = set.Option(index);
        return name == index.ToDefaultName() ? index.ToTwName() : name;
    }
}
