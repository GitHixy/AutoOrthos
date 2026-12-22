namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoOrthos.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.0", "Eureka Orthos, solo", [
            new(NoteKind.Added, "AutoOrthos plays Eureka Orthos for you, solo, from Khatun in Mor Dhona: the save slots, every floor, "
                + "the Pylon of Passage and the way out, on the same core as AutoPalace (walking, traps, fights, learning, maps)."),
            new(NoteKind.Added, "Protomanders on purpose: Witching and Storms when a pull goes wrong, Storms on Dread Beasts, "
                + "Steel, Strength and Lethargy before bosses, Sight and Safety from floor 21, Raising kept armed."),
            new(NoteKind.Added, "Orthos Potions bought at the synthesis node with Orthos Aetherpool Fragments when they run low."),
        ]),
    ];
}
