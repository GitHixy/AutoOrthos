using System.Collections.Generic;
using System;
using System.Numerics;
using AutoPalace.Game;

namespace AutoPalace.Dungeons;

/// <summary>
/// Eureka Orthos: Khatun at the Eight Sentinels in Mor Dhona, floors 1-100 (Excalibur on 99), Pylon of Passage,
/// Orthos Potions, protomanders. Ids from the game's sheets (DeepDungeon row 3, EObj, ENpc) and VBM's Deep Dungeon
/// module.
/// </summary>
public sealed class OrthosProfile : IDungeonProfile
{
    public string PluginName => "AutoOrthos";
    public string ShortCommand => "/aorth";
    public string Tagline => "Eureka Orthos, solo, on autopilot";
    public string SiteApi => "autoorthos";
    public string RepoUrl => "https://github.com/GitHixy/AutoOrthos";

    public string Name => "Eureka Orthos";
    public string Inside => "Eureka Orthos";
    public uint DeepDungeonId => 3;
    public int LastFloor => 100;
    public int ShortcutFloor => 21;
    public string ShortcutWords => "twenty-one";
    public (int Floor, string Title)[] Goals { get; } = [(100, "Once and Future King/Queen")];
    public string DataKey => "EurekaOrthos";

    // From 31 a party KO save can't go on, and the monsters' area attacks kill (Console Games Wiki).
    public int DeepFloor => 31;
    public int TankThreeFrom => 31;
    public int PairsApartFrom => 1;
    public int AreasKillFrom => 31;

    // Floor 1 starts at 81, the dungeon syncs to 90.
    public int LevelCap => 90;
    public int WantedLevel(int floor) => Math.Min(90, 81 + (floor + 2) / 3);

    // A boss every ten floors to 90, then Excalibur on 99: 100 is the way out.
    public bool IsBossFloor(int floor) => floor > 0 && floor % 10 == 0 || floor == 99;
    public int Bracket(int floor) => floor <= 0 ? 0 : Math.Clamp((floor - 1) / 10, 0, 9);

    public string EntryPlace => "Mor Dhona";
    public ushort EntryTerritory => 156;   // Mor Dhona
    public uint EntryAetheryte => 24;      // Revenant's Toll
    public uint EntryNpc => 1044504;       // Khatun, the Eight Sentinels
    public string EntryNpcName => "Khatun";
    public Vector3 EntryNpcPosition => new(670.06f, -1.19f, -112.02f);
    // The Eight Sentinels are behind the Crystal Gate: Burnel, by the aetheryte, takes us there.
    public uint EntryWarpNpc => 1044509;
    public string EntryWarpNpcName => "Burnel";
    public Vector3 EntryWarpNpcPosition => new(16.95f, 20.58f, -664.55f);

    public uint AppraiserNpc => 1044502;
    public string AppraiserName => "Valeroine";
    public Vector3 AppraiserPosition => new(672.61f, -1.20f, -117.18f);
    public string SackSuffix => "-tinged Sack";

    public uint PassageObject => 2013287;  // Pylon of Passage
    public string PassageName => "Pylon";
    public Vector2 RoomPitch => new(64f, 64f); // fitted on the Pylons seen on floors 1-50
    public uint BossExitObject => 2013286; // Pylon of Return
    // The dungeon's last floor is one way down to the exit.
    public Vector3 LastFloorEnd => new(0f, -696f, 6f);
    public uint LobbyExitObject => 2013290;
    // Coffers and the hoard use the same objects in every deep dungeon (VBM's AutoClear).
    public uint SilverCoffer => 2007357;
    public uint GoldCoffer => 2007358;
    public uint HoardObject => 2007542;
    // The Palace's five (the landmine first) and Orthos's own owlet trap.
    public uint[] TrapObjects { get; } = [2007182, 2007183, 2007184, 2007185, 2007186, 2013284];
    // Twintania's Clone, Turbine: it goes through Arm's Length and Inner Release, with which VBM takes us for immune and
    // leaves us far out. Not through her Biting Winds or Twisters.
    public IReadOnlyDictionary<uint, BossPush> BossPushes { get; } = new Dictionary<uint, BossPush>
    {
        [31467] = new(15f, 20f, new Dictionary<uint, float> { [0x3D1E] = 5.5f, [0x1E8910] = 2f }),
    };

    // Twintania's Clone: Twister, and Twisting Dive, which leaves one too. Touching it kills whatever the HP.
    public BossTwister? Twister { get; } = new([31468, 31471], 0x1E8910, new(-600f, 0f, -300f), 20f, new Dictionary<uint, float> { [0x3D1E] = 5.5f, [0x1E8910] = 2.5f });

    public uint PotionItem => 38944;
    public string PotionName => "Orthos Potion";
    // The synthesis node next to Khatun runs the exchange from a talk script: its shop has no name of its own.
    public string PotionMenuEntry => "Exchange artifacts";
    // One fragment per potion and one fragment per floor-30 clear: few to buy with, so none are required to start.
    public (int WarnBelow, int Required, int BuyUpTo) PotionDefaults => (20, 0, 20);
    // Coffers hold no potions here, only the fragments they're bought with.
    public bool PotionsDrop => false;
    public bool SilverHoldsStones => true;
    public int LateSilverFrom => 51;
    public int TankCrowdsFrom => 51;
    // What the coffers do hold: Hyper-Potions, an instant heal.
    public uint InstantPotionItem => 38956;
    public string InstantPotionName => "Hyper-Potion";

    // DeepDungeon row 3's sixteen slots, in order (DeepDungeonItem rows 20-35).
    public Pomander[] Items { get; } =
    [
        Pomander.Safety, Pomander.Sight, Pomander.Strength, Pomander.Steel, Pomander.Affluence, Pomander.Flight,
        Pomander.Alteration, Pomander.Purity, Pomander.Fortune, Pomander.Witching, Pomander.Serenity,
        Pomander.Lethargy, Pomander.Storms, Pomander.Intuition, Pomander.Raising, Pomander.Dread,
    ];

    /// <summary>
    /// Orthos Hoarhound: Abyssal Cry stuns, through an invulnerability too, and the bite that follows takes more than full HP. Three
    /// cast one after the other.
    /// </summary>
    public uint[] DeadlyInThrees { get; } = [12164];

    public Pomander[] Transformations { get; } = [Pomander.Dread];
    public Pomander? KillTransformation => Pomander.Dread;

    public Pomander ItemOfRow(uint row) => row switch
    {
        20 => Pomander.Lethargy,
        21 => Pomander.Storms,
        22 => Pomander.Dread,
        >= 23 and <= 33 => (Pomander)(row - 22),   // Safety (23) ... Serenity (33), numbered as the Palace's
        34 => Pomander.Intuition,
        35 => Pomander.Raising,
        _ => Pomander.None,
    };

    public string ItemName(Pomander item) => item == Pomander.None ? "none" : $"Protomander of {item}";

    public string StoneWord => "demiclone";
    // Onion Knight, Doga, Unei.
    public uint[] Allies { get; } = [12319, 12320, 12321];
    public (string Name, string What) Stone(byte stone) => stone switch
    {
        Engine.DemiclonePolicy.Unei => ("Unei", "a white mage: heals and shields us, damage over time"),
        Engine.DemiclonePolicy.Doga => ("Doga", "a black mage: big spells, and turns monsters to stone for a few seconds"),
        Engine.DemiclonePolicy.OnionKnight => ("Onion Knight", "the hardest hitter, heals us when low"),
        _ => ($"Demiclone {stone}", "fights beside us until the next floor"),
    };

    public (int Floor, string Name)[] Bosses { get; } =
    [
        (10, "Gancanagh"), (20, "Cloning Node"), (30, "Tiamat's Clone"), (40, "Twintania's Clone"),
        (50, "Servomechanical Chimera 14X"), (60, "Servomechanical Minotaur 16"), (70, "Aeturna"),
        (80, "Proto-Kaliya"), (90, "Administrator"), (99, "Excalibur"),
    ];
}
