using BotControllerApi;
using CounterStrikeSharp.API.Core;

namespace BotReplay;

internal readonly record struct ReplayWeapon(int Definition, string Classname, gear_slot_t Slot);

internal sealed record ReplayLoadout(List<ReplayWeapon> Weapons, List<string> Conflicts)
{
    private const uint WeaponSelectField = 1u << 6;
    private const gear_slot_t Primary = gear_slot_t.GEAR_SLOT_RIFLE;
    private const gear_slot_t Pistol = gear_slot_t.GEAR_SLOT_PISTOL;
    private const gear_slot_t Knife = gear_slot_t.GEAR_SLOT_KNIFE;
    private const gear_slot_t Grenade = gear_slot_t.GEAR_SLOT_GRENADES;

    // BotController v0.9.2 stores item definition indices and uses a shared knife ID.
    private static readonly Dictionary<int, (string Classname, gear_slot_t Slot)> Equipment = new()
    {
        [1] = ("weapon_deagle", Pistol),
        [2] = ("weapon_elite", Pistol),
        [3] = ("weapon_fiveseven", Pistol),
        [4] = ("weapon_glock", Pistol),
        [7] = ("weapon_ak47", Primary),
        [8] = ("weapon_aug", Primary),
        [9] = ("weapon_awp", Primary),
        [10] = ("weapon_famas", Primary),
        [11] = ("weapon_g3sg1", Primary),
        [13] = ("weapon_galilar", Primary),
        [14] = ("weapon_m249", Primary),
        [16] = ("weapon_m4a1", Primary),
        [17] = ("weapon_mac10", Primary),
        [19] = ("weapon_p90", Primary),
        [23] = ("weapon_mp5sd", Primary),
        [24] = ("weapon_ump45", Primary),
        [25] = ("weapon_xm1014", Primary),
        [26] = ("weapon_bizon", Primary),
        [27] = ("weapon_mag7", Primary),
        [28] = ("weapon_negev", Primary),
        [29] = ("weapon_sawedoff", Primary),
        [30] = ("weapon_tec9", Pistol),
        [31] = ("weapon_taser", Knife),
        [32] = ("weapon_hkp2000", Pistol),
        [33] = ("weapon_mp7", Primary),
        [34] = ("weapon_mp9", Primary),
        [35] = ("weapon_nova", Primary),
        [36] = ("weapon_p250", Pistol),
        [38] = ("weapon_scar20", Primary),
        [39] = ("weapon_sg556", Primary),
        [40] = ("weapon_ssg08", Primary),
        [43] = ("weapon_flashbang", Grenade),
        [44] = ("weapon_hegrenade", Grenade),
        [45] = ("weapon_smokegrenade", Grenade),
        [46] = ("weapon_molotov", Grenade),
        [47] = ("weapon_decoy", Grenade),
        [48] = ("weapon_incgrenade", Grenade),
        [60] = ("weapon_m4a1_silencer", Primary),
        [61] = ("weapon_usp_silencer", Pistol),
        [63] = ("weapon_cz75a", Pistol),
        [64] = ("weapon_revolver", Pistol)
    };

    internal static ReplayLoadout FromRecording(ReplayTick[] ticks, ReplayCommandFrame[] commands, bool terrorist)
    {
        var weapons = new List<ReplayWeapon>();
        var conflicts = new List<string>();
        var definitions = new HashSet<int>();
        var slots = new HashSet<gear_slot_t>();
        for (int i = 0; i < ticks.Length; i++)
        {
            Add(ticks[i].WeaponDefIndex);
            if ((commands[i].Fields & WeaponSelectField) != 0) Add(commands[i].WeaponSelect);
            if (ticks[i].EventFlags != 0) Add(ticks[i].EventWeaponDefIndex);
        }
        return new ReplayLoadout(weapons, conflicts);

        void Add(int definition)
        {
            if (definition is 46 or 48) definition = terrorist ? 46 : 48;
            if (definition == BotController.KnifeDef)
            {
                AddWeapon(new ReplayWeapon(definition, terrorist ? "weapon_knife_t" : "weapon_knife", Knife));
            }
            else if (Equipment.TryGetValue(definition, out var item))
            {
                AddWeapon(new ReplayWeapon(definition, item.Classname, item.Slot));
            }
        }

        void AddWeapon(ReplayWeapon weapon)
        {
            if (!definitions.Add(weapon.Definition)) return;
            if (weapon.Slot == Grenade || slots.Add(weapon.Slot)) weapons.Add(weapon);
            else conflicts.Add(weapon.Classname);
        }
    }
}
