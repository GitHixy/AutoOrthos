namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoOrthos.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.1", "Dodges that keep walking", [
            new(NoteKind.Fixed, "Dodging a monster's move no longer stutters: the walk was stopped and started again several "
                + "times a second, so the character barely moved. Hiding from the Demolisher's Self-detonate and the "
                + "Behemoth's Ecliptic Meteor works now."),
            new(NoteKind.Improved, "Gazes: keeps fighting for most of the cast and turns away for the last second and a half."),
            new(NoteKind.Improved, "With the Pylon open, tanks taking packs walk round the monsters on the way, and behind the "
                + "set's clock it goes straight there."),
            new(NoteKind.Changed, "Protomanders: Strength on every boss, a spare Strength or Storms to catch up with the clock "
                + "(one Storms is kept for a Dread Beast), and no Storms on a Dread Beast we're walking away from."),
            new(NoteKind.Changed, "Orthos Potions last longer: drunk at half HP with a pack on us instead of 70%."),
            new(NoteKind.Fixed, "Non-English clients: the job is recognised, so the ranged pull and the records work."),
        ]),
        new("0.1.0", "Eureka Orthos, solo", [
            new(NoteKind.Added, "AutoOrthos plays Eureka Orthos for you, solo, from Khatun in Mor Dhona: the save slots, every floor, "
                + "the Pylon of Passage and the way out, on the same core as AutoPalace (walking, traps, fights, learning, maps)."),
            new(NoteKind.Added, "Protomanders on purpose: Witching and Storms when a pull goes wrong, Storms on Dread Beasts, "
                + "Steel, Strength and Lethargy before bosses, Sight and Safety from floor 21, Raising kept armed."),
            new(NoteKind.Added, "Orthos Potions bought at the synthesis node with Orthos Aetherpool Fragments when they run low."),
        ]),
    ];
}
