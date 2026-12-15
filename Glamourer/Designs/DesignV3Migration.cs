using Newtonsoft.Json.Linq;

namespace Glamourer.Designs;

/// <summary> What a design written by a newer Glamourer held that this version cannot represent and dropped. </summary>
[Flags]
public enum DesignV3Loss : byte
{
    None               = 0,
    DawntrailDyeValues = 1 << 0,
    PartialDyeReset    = 1 << 1,
    RevertAdvancedDyes = 1 << 2,
    LinkConditions     = 1 << 3,
    ModSettings        = 1 << 4,
}

/// <summary> Maps the JSON of newer upstream Glamourer (design FileVersion 3, and its FileVersion 1 temporary designs) onto the formats this version reads. </summary>
public static class DesignV3Migration
{
    private static readonly string[] DawntrailDyeKeys =
        ["Roughness", "Metalness", "Sheen", "SheenTint", "SheenAperture", "Exposure", "Anisotropy", "SphereMapMask", "SphereMapIndex"];

    public static JObject ToDesignV2(JObject design, out DesignV3Loss loss)
    {
        var ret = ToBaseV1(design, out loss);
        ret["FileVersion"] = 2;
        foreach (var date in (string[])["CreationDate", "LastEdit"])
        {
            if (ret[date] is JValue { Type: JTokenType.Integer } milliseconds)
                ret[date] = DateTimeOffset.FromUnixTimeMilliseconds((long)milliseconds);
        }

        if (ret["ResetAdvancedDyes"] is { Type: not JTokenType.Boolean } reset)
        {
            ret["ResetAdvancedDyes"] = AnySlot(reset);
            if (AnySlot(reset))
                loss |= DesignV3Loss.PartialDyeReset;
        }

        if (AnySlot(ret["RevertAdvancedDyes"]))
            loss |= DesignV3Loss.RevertAdvancedDyes;

        if (ret["Links"] is JObject links
         && links.PropertyValues().SelectMany(order => order.OfType<JObject>()).Any(link => link["Conditions"] is JObject c
             && ((int?)c["Gearset"] is not null || (int?)c["JobGroup"] is not (null or 1))))
            loss |= DesignV3Loss.LinkConditions;

        if (ret["Mods"] is JArray mods)
        {
            var v2Mods = new JArray();
            foreach (var mod in mods.OfType<JObject>())
            {
                if (ModToV2(mod, ref loss) is { } v2Mod)
                    v2Mods.Add(v2Mod);
            }

            ret["Mods"] = v2Mods;
        }

        return ret;
    }

    public static JObject ToBaseV1(JObject design, out DesignV3Loss loss)
    {
        var ret = (JObject)design.DeepClone();
        loss = DesignV3Loss.None;
        foreach (var row in (ret["Materials"] as JObject)?.PropertyValues().OfType<JObject>() ?? [])
        {
            if (DawntrailDyeKeys.Any(row.ContainsKey))
                loss |= DesignV3Loss.DawntrailDyeValues;
            row["SpecularA"] ??= 1f;
            row["Gloss"]     ??= 20f;
        }

        return ret;
    }

    private static bool AnySlot(JToken? slots)
        => slots switch
        {
            JValue { Type: JTokenType.Boolean } value => (bool)value,
            JValue { Type: JTokenType.Integer } value => (ulong)value != 0,
            JObject parts                             => parts.PropertyValues().Any(AnySlot),
            _                                         => false,
        };

    private static JObject? ModToV2(JObject mod, ref DesignV3Loss loss)
    {
        var state = (int?)mod["Version"] is null or 1 ? ((string?)mod["State"])?.ToLowerInvariant() : null;
        if (state is not ("enabled" or "disabled" or "inherited" or "removetemporary"))
        {
            loss |= DesignV3Loss.ModSettings;
            return null;
        }

        var ret = new JObject
        {
            ["Name"]      = mod["Name"],
            ["Directory"] = mod["Directory"],
            ["Enabled"]   = state is "enabled",
            ["Inherit"]   = state is "inherited",
            ["Remove"]    = state is "removetemporary",
        };
        if (state is not "enabled")
            return ret;

        if (mod["Priority"] is JValue { Type: JTokenType.Integer } priority)
            ret["Priority"] = priority;
        else
            loss |= DesignV3Loss.ModSettings;

        var settings = new JObject();
        foreach (var group in mod["Settings"]?.OfType<JObject>() ?? [])
        {
            if ((string?)group["Name"] is not { Length: > 0 } groupName)
            {
                loss |= DesignV3Loss.ModSettings;
                continue;
            }

            var enabled = new JArray();
            foreach (var option in group["Options"]?.OfType<JObject>() ?? [])
            {
                switch (((string?)option["State"])?.ToLowerInvariant())
                {
                    case "enabled" or "true" when (string?)option["Name"] is { Length: > 0 } name:
                        enabled.Add(name);
                        break;
                    case "disabled" or "false": break;
                    default:
                        loss |= DesignV3Loss.ModSettings;
                        break;
                }
            }

            settings[groupName] = enabled;
        }

        ret["Settings"] = settings;
        return ret;
    }
}
