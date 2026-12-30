namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoOrthos.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.116", "Last stop before 1.0", [
            new(NoteKind.Improved, "From floor 31: when VBM stays in an attack, the bot now walks out after 0.45 seconds instead of at the last moment."),
            new(NoteKind.Fixed, "Shuffling half a yalm to and fro inside an attack no longer counts as leaving it: the bot steps in and walks out."),
            new(NoteKind.Fixed, "The walk away from an attack, or from a monster that blows up as it dies, starts at once instead of waiting seconds for a route."),
            new(NoteKind.Fixed, "After an Alteration, the bot stopped 10 yalms from the small monsters that die in one hit and turned back. It now walks right up to them."),
            new(NoteKind.Improved, "A Serenity found with the exit already open is kept for the next floor, unless three are held."),
        ]),
        new("0.1.115", "Why it does that", [
            new(NoteKind.Added, "The overlay lists the last five decisions and why: a coffer opened or left, a rest, a dodge, a defensive, a pomander used or kept. What still holds is lit, the rest goes faint. It can be turned off in Settings."),
            new(NoteKind.Added, "The overlay's height can be dragged, and NOW, DANGER and EchoAI fold away with a click on their title. The list of decisions stays in sight."),
            new(NoteKind.Improved, "After a revival nothing new is woken until the Weakness is over, unless you're late. About 4 in 10 fights begun right after getting up ended in another knock-out."),
            new(NoteKind.Fixed, "Tanks: the interrupt goes before the defensives on a room-wide blast such as Quake. Their animations could take up the whole cast."),
            new(NoteKind.Fixed, "A monster asleep in the only corridor to the exit could stop the walk for two minutes. The straight way is now taken when there is no way round."),
            new(NoteKind.Fixed, "Standing still in a doorway with the exit open, the character walked on into the wrong room. It now heads for the exit."),
            new(NoteKind.Fixed, "Ranged jobs kept trying to shoot a monster the game says is out of sight. They now walk round until it shows."),
        ]),
        new("0.1.114", "Three Hoarhounds", [
            new(NoteKind.Improved, "Three Orthos Hoarhounds on you (floors 45-49): a Witching, a Lethargy, a Storms or a Dread is used at once, for tanks too. Their Abyssal Cry stuns even through an invulnerability, and the bite that follows kills from full HP."),
            new(NoteKind.Fixed, "Every kind of stun, sleep and petrification is recognised. An unknown one was taken for a wall in the way, and the tries to reach cover were wasted on it."),
            new(NoteKind.Fixed, "A death to an attack without a cast is put down to the monster that landed it, not to one killed earlier on the floor."),
        ]),
        new("0.1.113", "Lethargy and floor 99", [
            new(NoteKind.Fixed, "Attacks slowed by Lethargy: after leaving the area, the character was taken for stuck and walked back into it before it landed. It now waits outside."),
            new(NoteKind.Fixed, "Floor 99: an exit already in sight before the fight no longer counts as the boss being dead, which would skip the preparation."),
        ]),
        new("0.1.112", "Twisters and Sickly Sneeze", [
            new(NoteKind.Fixed, "Twintania's Clone (floor 40): the character could step off a Twister, not see it yet, take it for gone and walk back into it, dying from full HP. Now it waits for the Twister to show up. Reported by a player."),
            new(NoteKind.Fixed, "Sickly Sneeze (Orthos Goobbue, floors 45-47) has no marker, so its size wasn't known, and from just out of its reach the character ran through it to get behind the monster. Now it stays out of reach, or steps back. Reported by a player."),
            new(NoteKind.Fixed, "The entrance, the appraiser, the shops and the innkeeper are talked to even when the camera faces another way. The game refused, and the character stood there trying again and again."),
        ]),
        new("0.1.111", "Safer walks between rooms", [
            new(NoteKind.Fixed, "On the way to a hiding place, the character waits for another attack that is about to land across it, instead of running through it."),
            new(NoteKind.Fixed, "With nothing left to fight and the Pylon of Passage still closed, the character walks to another room. It now stops as soon as a monster is in sight there, and pulls from a distance. It used to walk right up to the group and wake them all."),
            new(NoteKind.Improved, "With the Pylon of Passage open, a lone sleeping monster that can't be passed without waking it is pulled from range first, instead of being walked into. Tanks taking packs still walk in. Reported by a player."),
            new(NoteKind.Improved, "Going back and forth against the same wall with nothing to fight in reach, the character goes to another room after 20 seconds, instead of trying the same spot again."),
        ]),
        new("0.1.110", "Tanks in deadly attacks", [
            new(NoteKind.Fixed, "Tanks, from floor 31 on: when BossMod stops just inside an attack on the ground, the character walks out of it by itself in a fight too, as it already did on the other jobs. These attacks can kill a tank at full HP."),
            new(NoteKind.Improved, "In dreadnaught form, the character goes somewhere else the second time it runs into the same wall, not the third, so less of the transformation is lost. Reported by a player."),
        ]),
        new("0.1.109", "Run time and coffers by the exit", [
            new(NoteKind.Added, "The overlay shows how long the title run has taken so far, next to the floor. Only the time inside counts, not the breaks between sessions."),
            new(NoteKind.Fixed, "A coffer next to the way out could be left behind without a way to it being looked for, when another coffer had just been given up. Reported by a player."),
            new(NoteKind.Improved, "Viper, Reaper and Samurai use their ranged attack while they wait for a monster to come, or keep away from one on purpose. They used to stand there doing nothing."),
        ]),
        new("0.1.108", "Corners, Pox and dodging", [
            new(NoteKind.Fixed, "In a fight, a monster close enough to hit but out of sight behind a corner is walked around to. The character could stand there taking hits without fighting back."),
            new(NoteKind.Fixed, "With Accursed Pox, HP doesn't come back by resting: the character no longer stops to wait for it, and uses potions instead."),
            new(NoteKind.Fixed, "Ring-shaped attacks aimed at us on normal floors: the character goes to the safe middle at its real size, or out of the ring when that is closer."),
            new(NoteKind.Improved, "Getting out of a cone takes the shortest way out, not always the monster's back, and never through the cone."),
            new(NoteKind.Fixed, "BossMod could stop working while the next floor was loading, and the run stood still until it was reloaded."),
        ]),
        new("0.1.107", "Dread Beasts and late silver", [
            new(NoteKind.Fixed, "Tanks no longer count a Dread Beast walking toward the fight as part of the pack: they move the fight away from it. Reported by a player."),
            new(NoteKind.Improved, "From floor 51, a silver coffer within 10 yalms is opened even when the set is late, with room for a demiclone and HP at 95% or more. Suggested by a player."),
        ]),
        new("0.1.106", "Twisters and Dread Beasts", [
            new(NoteKind.Fixed, "Twintania's Clone (floor 40): the character waited beside a Twister for 5 seconds and could then walk back into it, dying from full HP. Now it stays away until the Twister is gone. Reported by a player."),
            new(NoteKind.Fixed, "A Protomander of Storms used earlier on a floor no longer stops a second one from being used on a Dread Beast. With Storms in the bag, the character stood back from the beast for minutes, then died to it. Reported by a player."),
            new(NoteKind.Fixed, "Two or more monsters asleep halfway to the open exit are now pulled out from range one by one, like those right next to it. The character could walk past them and wake both. For damage dealers and healers, and tanks where they fight one at a time. Reported by a player."),
        ]),
        new("0.1.105", "Steadier on the way out", [
            new(NoteKind.Fixed, "Going for a monster asleep on the way to the exit, it could pick it, drop it and pick it again several times a second. The one it chose now stays chosen."),
            new(NoteKind.Fixed, "Running into the same wall again with the exit already open, it now walks to the exit by itself the second time, and one possible trap on the way no longer stops it."),
            new(NoteKind.Fixed, "Hidden from one attack while another one is cast on us: it chose a way out but stood still. It now walks out of it."),
            new(NoteKind.Fixed, "Tanks no longer walk up to a monster to interrupt it on floors where abilities are blocked: they go straight to cover."),
            new(NoteKind.Improved, "Warriors, Dark Knights and Gunbreakers on the deep floors kill monsters under a Witching one at a time when there are three or more, so fewer are left when it wears off."),
            new(NoteKind.Fixed, "Moving a fight off the path of a monster that walks about no longer stops working after a few times on the same floor."),
        ]),
        new("0.1.104", "Hoards and coffers", [
            new(NoteKind.Fixed, "Monsters that blow up once dead (Orthos Ice Sprite, Huldu and Dreamer in the Traverse): out of reach it could walk back in towards the next monster before the explosion. It now stands still until it is over."),
            new(NoteKind.Fixed, "On its way to the Accursed Hoard it walked past sleeping monsters and only fought once attacked. They are now pulled out from range first, one at a time."),
            new(NoteKind.Fixed, "A revealed Accursed Hoard that went out of sight for a moment, during a fight or around a corner, was taken for dug up and left there. It is now gone back to."),
            new(NoteKind.Improved, "Tanks too open the gold coffers with no monster next to them before the next pack, up to 30 yalms away."),
            new(NoteKind.Fixed, "With the set running late, a gold coffer right next to us was chosen and then dropped a moment later, and not tried again. It is now opened, before the next fight."),
        ]),
        new("0.1.103", "A clear shot", [
            new(NoteKind.Fixed, "Pulls from range with a corner or something small in the way: it stood there trying to shoot, sometimes twice from the same spot. The game is now asked whether the monster is in sight before stopping, and a refused shot is tried again from closer."),
            new(NoteKind.Fixed, "Two pulled instead of one: a patrol that walked in just as the first shot went at another monster became the new target, and both came. The one already being shot at is now kept."),
            new(NoteKind.Improved, "Everyone but tanks: gold coffers with no monster next to them are opened before the next fight. Ranged jobs shot at the next monster in sight and left up to twice as many shut as tanks."),
            new(NoteKind.Fixed, "Hoard sacks: with the last one appraised, the appraiser's list could stay open and it kept clicking on it for up to two minutes. It closes it after 3 seconds."),
            new(NoteKind.Improved, "When a fight ends rooms away from where it began, it goes back for the coffers left there: from up to 80 yalms instead of 45, if the way wakes nobody."),
        ]),
        new("0.1.102", "Ranged pulls", [
            new(NoteKind.Fixed, "Ranged pulls: when the game refused the shot because something small was in the way, the same spot was tried again for up to 20 seconds. Now it steps closer."),
        ]),
        new("0.1.101", "The dangerous ones first", [
            new(NoteKind.Changed, "Tanks: never four at once from floor 31. Packs of three go on as before."),
            new(NoteKind.Improved, "Who dies first: with several monsters on you, the one that hits hardest for the HP it has left. How hard each one hits comes from the fight recordings players share. Two asleep together: the harder one is pulled out first."),
            new(NoteKind.Improved, "Melee, ranged and casters: a patrol walking about in the same room as sleeping monsters is pulled first, before it joins the fight halfway."),
            new(NoteKind.Fixed, "Ranged jobs turning round before a sleeping monster no longer stop in the way of a patrol."),
            new(NoteKind.Improved, "Gold coffers in other rooms, with the exit open and time to spare, are now fetched on every floor, the deepest too, when no monster is near them nor on the way. Runs that reach the hard sets with more pomanders get through them more often."),
            new(NoteKind.Added, "Bard, Machinist and Dancer use Peloton between fights while Sprint is on cooldown."),
            new(NoteKind.Added, "Skills nobody was pressing: Troubadour (Bard), Equilibrium and Shake It Off (Warrior), Bulwark and Divine Veil (Paladin), Dark Missionary (Dark Knight), Heart of Light (Gunbreaker), Manaward (Black Mage), Addle (casters) and Second Wind (melee)."),
        ]),
        new("0.1.100", "The right save slot", [
            new(NoteKind.Fixed, "Continue a run you started yourself: it suggested the slot of the bot's last run even when that run was over, and the game won't open that one. It now suggests the other slot, and a wrong pick can be corrected."),
            new(NoteKind.Fixed, "Going to an inn: the trip could stop in front of the innkeeper and give up instead of asking for the room."),
        ]),
        new("0.1.99", "Home after the run", [
            new(NoteKind.Added, "After a lost title run, or at the end of a run plan, the bot can stop and go home, to an inn you pick or to your Free Company's house. It needs Mapping the Realm. It's new and hasn't been tried in every city yet: if a trip fails, it stays where it is and says so."),
            new(NoteKind.Fixed, "The dungeon's last floor now counts as cleared when you use its exit yourself with the bot running."),
        ]),
        new("0.1.98", "Short steps in boss fights", [
            new(NoteKind.Fixed, "Boss fights: since the last few versions, short dodges made by the plugin could be cancelled as soon as they began."),
        ]),
        new("0.1.97", "Tanks let monsters sleep", [
            new(NoteKind.Fixed, "Tanks: Reprisal no longer goes off with a monster asleep in its reach, which it woke up. Area attacks wait too while two or more sleep in reach. Reported by a player."),
            new(NoteKind.Fixed, "Dread was dropped the moment it took effect when HP was already under 25%. With three or more monsters on you it now stays for at least 5 seconds."),
        ]),
        new("0.1.96", "Twintania's Twisters", [
            new(NoteKind.Fixed, "Twintania's Clone (floor 40): after stepping away from a Twister, the character could walk straight back into it to return next to the boss, and die "
                + "from full HP. Now it stays where it stepped until the Twister is gone, and goes on attacking from there. Reported by a player."),
        ]),
        new("0.1.95", "Tanks and crowded rooms", [
            new(NoteKind.Improved, "Tanks from floor 51: with three or more other monsters within 18 yalms, one is pulled out from range and fought away from the rest, instead of "
                + "in the middle of them. If a fight starts there, the tank backs away the way it came. Packs stay as they were. Reported by a player."),
            new(NoteKind.Fixed, "Tanks taking packs: after pulling a mimic from range, they now back away from the others with it."),
        ]),
        new("0.1.94", "Coffers, mimics and altered rooms", [
            new(NoteKind.Improved, "Mimics are pulled one at a time from range when others sleep next to them, by tanks too. Reported by a player."),
            new(NoteKind.Fixed, "With three of a protomander held, a coffer's one was sometimes left behind after VBM used one to make room, or for the next fight. Now that coffer comes first. Reported by a player."),
            new(NoteKind.Improved, "The wait for a dead monster's kill to count is only for when the Pylon is close to opening."),
            new(NoteKind.Improved, "Bug reports also carry the log lines from before the last death, unless the game was restarted since."),
        ]),
        new("0.1.93", "Protomanders used by VBM or by hand count", [
            new(NoteKind.Fixed, "A protomander used by hand, or by VBM's own setting to make room for a coffer's, went unnoticed, and a second one could follow for nothing "
                + "(an Intuition for a hoard already shown). Now it counts as used on that floor. Reported by a player."),
        ]),
        new("0.1.92", "Storms on Auto-heal Penalty floors", [
            new(NoteKind.Added, "Title runs from floor 31, floors with the Auto-heal Penalty: with two or more Storms held, one is used at the start. Monsters don't "
                + "heal back up there, so every kill of the floor takes a hit or two. The last one is still kept for a Dread Beast. Suggested by a player."),
            new(NoteKind.Fixed, "A dodge that started right after a protomander took the short pause it causes for a wall, and gave up the right way out. Reported by a player."),
        ]),
        new("0.1.91", "Clemency, and coffers when late", [
            new(NoteKind.Added, "Paladin: Clemency in a fight, under 50% HP when no instant potion is about to be ready and under 35% in any case. Before, it was "
                + "only cast between fights. Reported by a player."),
            new(NoteKind.Fixed, "Title runs from floor 31, behind schedule: gold coffers were ignored for the rest of the floor, even right next to the way. Now those "
                + "within a few steps are always opened, and those a little farther with 5 minutes or more to spare. Reported by a player."),
            new(NoteKind.Fixed, "Title runs from floor 31: with one coffer guarded by sleeping monsters, the free ones nearby were left too. Now the free gold ones "
                + "are opened, with 5 minutes or more to spare."),
        ]),
        new("0.1.90", "Demiclones kept for longer floors", [
            new(NoteKind.Fixed, "A spare demiclone was sometimes called with the Pylon one kill from opening, and lost on leaving the floor. From 7 of 11 on "
                + "the Pylon's count, when the next kill opens it more often than not, it's kept. Reported by a player."),
        ]),
        new("0.1.89", "Gold coffers by the way out", [
            new(NoteKind.Fixed, "Title runs from floor 31: with the Pylon open, gold coffers more than about 5 yalms off the way were left behind, "
                + "even with plenty of time in the set. Now they're opened with 5 minutes or more to spare, when nothing is asleep near them. Reported by a player."),
        ]),
        new("0.1.88", "Waiting for the kill to count", [
            new(NoteKind.Fixed, "Monsters that blow up as they die count as killed about 2 seconds later. With the Pylon still closed, the bot could start "
                + "another fight in between for nothing. Now it waits for that kill to count. Suggested by a player."),
            new(NoteKind.Fixed, "The Raising switch in the pomander settings: turned off, one was still used early on a title run. Now it stays in the bag until HP "
                + "gets low in a fight. Reported by a player."),
            new(NoteKind.Improved, "The pomander settings say what they do, and warn that VBM's own automatic pomanders should be off while the plugin's are on."),
        ]),
        new("0.1.87", "Shields for four more jobs", [
            new(NoteKind.Added, "Reaper, Summoner, Samurai and Pictomancer now use their own shield in every fight: Arcane Crest, Radiant Aegis, "
                + "Third Eye (Tengentsu) and Tempera Coat. Before, plain attacks never set them off. Asked by a player."),
        ]),
        new("0.1.86", "EchoAI watches the patrols", [
            new(NoteKind.Added, "EchoAI follows the monsters that walk about and learns their rounds on the floor. When one is about to come within reach of a fight with one or two monsters, the fight moves off its path before it joins. The overlay says which one is coming and in how many seconds. A tank taking packs still takes them."),
            new(NoteKind.Fixed, "Twintania's Clone (floor 40): the Twisters that appear under your feet could kill you from full HP, because the step away began only after the cast. Now it begins just before the end. Reported by a player."),
            new(NoteKind.Fixed, "Moving a fight away from sleeping monsters: once at the quiet spot, VBM could walk you straight back next to them. Now you stay there until the monster has come to you. And the spot is no longer picked next to another monster that sleeps."),
            new(NoteKind.Improved, "When turning off BossModReborn takes some of VBM's functions away, the plugin now says so and how to fix it, instead of only that VBM isn't answering. Reported by a player."),
            new(NoteKind.Improved, "An answer to one of your bug reports is now hard to miss: a pulsing bar across the overlay and the main window, until you click it to read."),
            new(NoteKind.Fixed, "With Mapping the Realm, on the first floor with a new layout VBM could be without a map of the walls for half a minute, and get stuck on the rocks in the middle of rooms. Now it waits for the floor to be in place, and tries again sooner. Reported by a player."),
        ]),
        new("0.1.85", "Let them sleep", [
            new(NoteKind.Added, "Cinematic camera: twelve new shots. Zooms out and in, from the floor up, straight down; in a fight what the monster sees, over its shoulder, a duel from the side; on a boss its entrance, the whole room from above and one for the victory."),
            new(NoteKind.Fixed, "Tanks: with one or two monsters on you, area attacks could wake others sleeping right next to the fight, most of all a Warrior's under Raw Intuition or Bloodwhetting. Now they hit one at a time there, unless the plan has room for the ones asleep. Reported by a player."),
        ]),
        new("0.1.84", "The camera follows the run", [
            new(NoteKind.Fixed, "The cinematic camera's key works only while this plugin is running, and the camera goes off when the run ends. With the same key set in several of the plugins, one that wasn't playing could answer."),
        ]),
        new("0.1.83", "Straight out of attacks", [
            new(NoteKind.Fixed, "With Mapping the Realm, a short step out of an attack could turn into a jump: it backed up into the attack for the run-up first. Now, with nothing in the way, it walks straight out."),
        ]),
        new("0.1.82", "The gold next to the silver", [
            new(NoteKind.Fixed, "With the aetherpool at 99/99 silver coffers are left, but while one was the closest, the gold ones nearby were skipped too, even one it was already walking to. Now the free gold ones are opened. Reported by a player."),
        ]),
        new("0.1.81", "Cinematic camera", [
            new(NoteKind.Added, "Cinematic camera: pick a key in Settings, BossMod and feedback, and press it to film the bot. The camera cuts between seven kinds of shot. The interface goes away: what's left is the fight's numbers, your HP and the target's, and a panel with what the bot is doing. The key again brings everything back. It changes only the picture, not how the bot plays."),
            new(NoteKind.Fixed, "With Mapping the Realm doing the walking, it could run into the wall beside a door and stay there. The map of the walls we draw for VBM showed the sides of a doorway as open ground: now only its middle is, and VBM goes through there. Reported by a player."),
            new(NoteKind.Fixed, "Maps already drawn that way are drawn again on their own, once, the first time you're on those floors. VBM uses the new one from the next time you enter."),
            new(NoteKind.Improved, "Tanks pull nothing more in while they fight a mimic."),
        ]),
        new("0.1.80", "The next room's gold", [
            new(NoteKind.Improved, "About a quarter of the gold coffers were in rooms it never walked into. With the exit open and at least 10 minutes to spare, it now fetches the free ones close by, for more protomanders. Only when no monster is asleep around them or on the way, and no possible trap either. Up to floor 30. Suggested by a player."),
            new(NoteKind.Improved, "With three protomanders of Witching the next one stays in its coffer, and on many floors it held three without using any. Holding three, it now uses one on two monsters instead of waiting for three. Not while a tank takes packs. Suggested by a player."),
            new(NoteKind.Changed, "Mapping the Realm (2.0 or later) now does the walking in place of vnavmesh. Install it, then turn vnavmesh off: the setup guide has its repository and reminds you when both are on. If you only have vnavmesh, everything works as before."),
            new(NoteKind.Added, "VBM draws the walls and pillars of a floor with vnavmesh, and without it would walk into them. With Mapping the Realm, the plugin now draws that map for it."),
            new(NoteKind.Added, "A badge in the overlay tells what walks and whether the ground here is ready (its mesh), still being built or missing."),
            new(NoteKind.Fixed, "On the way to the open exit, a walk cut short by a fight counted as being stuck. After three of them it could stand still for up to a minute."),
        ]),
        new("0.1.79", "Quiet feet", [
            new(NoteKind.Improved, "Monsters that hear: it walked past them until a fight began, then ran and woke them too. Now it keeps walking near them in a fight as well, and runs as soon as a monster casts, there's something to get away from, or HP is under 50%. Not for tanks taking packs. Reported by a player."),
            new(NoteKind.Improved, "The last protomander of Strength was kept for the boss even with the set about to run out. With seven minutes left and the boss not reached, it is used at once: it lasts to the end of the set. Suggested by a player."),
        ]),
        new("0.1.78", "Gold after getting stuck", [
            new(NoteKind.Fixed, "Getting stuck near a coffer switched off all the coffers of that floor, gold ones in other rooms included. Now only those within 20 yalms of that spot are left, and the others we come by are opened. Reported by a player."),
        ]),
        new("0.1.77", "The other way round", [
            new(NoteKind.Fixed, "Damage dealers and healers: when pulling one monster out of a group from range failed, it walked into the group instead. Now it stays out, and Machinist, Bard and Dancer send the first shot themselves when VBM doesn't."),
            new(NoteKind.Improved, "Big groups, such as treasure rooms: when one monster can't be pulled out on its own, it tries from a tighter spot and then another monster of the group, before anyone walks in among them. Reported by a player."),
            new(NoteKind.Fixed, "In a room with a block in the middle and possible traps all along one side, it stood there and then walked over them. Now it looks for the way round the other side first, up to 40 yalms longer, as long as that wakes no more monsters. Reported by a player."),
            new(NoteKind.Improved, "Resting, or waiting out a trap's debuff, with a monster close by: it goes to a quiet spot first, and moves again when one comes along. Reported by a player."),
        ]),
        new("0.1.76", "Time for gold", [
            new(NoteKind.Improved, "Gold coffers with the way out open: a longer walk for them, up to 50 yalms instead of 25, before the deep floors and with 10 minutes or more to spare in the set. Still not with monsters asleep around them or on the way. Suggested by a player."),
        ]),
        new("0.1.75", "Not when you're nearly out", [
            new(NoteKind.Fixed, "Tanks: an attack to run or hide from (the Orthos Kelpie's Bloody Puddle, the Heavenly Naga's Baleful Roar) used the invulnerability two seconds before it landed, even when you were about to get out of it. Now it's kept if you get there in time. Reported by a player."),
        ]),
        new("0.1.74", "Turbine", [
            new(NoteKind.Fixed, "Twintania's Clone (floor 40), Turbine: before the throw you went back and forth and were often thrown into a Biting Wind. Now you stand still where the throw lands clear of them, whenever there's such a spot. Reported by a player."),
        ]),
        new("0.1.73", "Eyes on the target", [
            new(NoteKind.Fixed, "Every job but the tanks: skills that hit several monsters could go off at two sleeping ones up to 25 yalms away instead of at the target, and wake both. Machinist above all, with Checkmate and Double Check. Off the boss floors they now always go at the target."),
            new(NoteKind.Fixed, "Every job but the tanks: in a fight with one monster, a dodge could bring a sleeping one closer, and the next shot went to it. Now the target stays the same until it's dead."),
            new(NoteKind.Fixed, "With three of a protomander already, one is used to take the coffer's. About one time in ten the coffer was then left, because the way out had opened or a monster attacked. Now we go back for it, and none is used for a coffer we can't get back to. Reported by a player."),
        ]),
        new("0.1.72", "Your run, continued", [
            new(NoteKind.Added, "Continue a solo run you started yourself: in the main window, pick its floor and save slot and it becomes the title run. Suggested by a player."),
            new(NoteKind.Fixed, "Started inside a run of yours, the plugin began a new attempt after the set and could reset a save slot. Now it stops there and leaves both saves alone."),
            new(NoteKind.Fixed, "A Protomander of Steel was used for low HP with the last monster already dying. Now it's kept when the fight is about to end, unless HP is under 25%. Reported by a player."),
        ]),
        new("0.1.71", "Clear the way out", [
            new(NoteKind.Improved, "With the way out open past a Dread Beast and others asleep on every way there, it now pulls those out from range, one at a time, and fights them away from the beast. Suggested by a player."),
        ]),
        new("0.1.70", "Watch, then walk", [
            new(NoteKind.Fixed, "With the way out open and a Dread Beast in between, rooms away, it ran back and forth between two rooms. Now it stands back, watches the beast and goes round it once it looks away, on a path that wakes nobody else. Reported by a player."),
        ]),
        new("0.1.69", "Let them sleep", [
            new(NoteKind.Fixed, "Machinist: a skill that splashes could still wake a monster next to the target: the hold came late and ended as the target walked away. Now it covers everything on you and lasts 2 seconds longer."),
        ]),
        new("0.1.68", "No coffer left behind", [
            new(NoteKind.Fixed, "Every job but the tanks: with one coffer left alone because monsters sleep around it, the free ones nearby were left too. Now they're opened."),
            new(NoteKind.Fixed, "Machinist: Checkmate, Double Check and Ricochet splash around the target and woke who slept next to it. They wait until nobody does."),
        ]),
        new("0.1.67", "The Warrior's big hits", [
            new(NoteKind.Fixed, "Warrior: Primal Rend was kept to its last seconds, so off the bosses it was lost about half the time, and Primal Ruination with it. Now they go as soon as they're ready next to the target, still never over a possible trap or under an attack about to land."),
        ]),
        new("0.1.66", "A card, not a window", [
            new(NoteKind.Improved, "What's new after an update is now a small card in the bottom right corner that leaves by itself, never in a fight. Settings, After an update: the card, the full window, or nothing. Suggested by a player."),
            new(NoteKind.Fixed, "With a required plugin missing, the main window opened at every login. Now the card says which one, and the window opens only if you ask."),
            new(NoteKind.Improved, "An attack that throws you or draws you in, with a known or possible trap on the way: Arm's Length or Surecast goes up just before it lands, if ready."),
        ]),
        new("0.1.65", "Out first, then the pomander", [
            new(NoteKind.Fixed, "Using a protomander roots you for about a second and a half, and it could happen in the middle of a dodge, with the attack about to land. Now it waits until you're out. Reported by a player."),
            new(NoteKind.Fixed, "Dread taken as a last resort was dropped a second later under 40% HP, for nothing. In a fight it now stays until 25%, and hard hits are still dodged while transformed."),
            new(NoteKind.Improved, "A death is put down to the attack that really landed, so the right one is learned from."),
        ]),
        new("0.1.64", "Let them sleep", [
            new(NoteKind.Fixed, "Dodging and backing away from a pack wake fewer monsters: it turns back sooner when it nears sleeping ones, and takes the quieter way out of an attack when there's time."),
            new(NoteKind.Fixed, "On a floor with knockbacks disabled, Dread kills nothing and keeps you from healing. If you're in that form there, whoever used it, it goes back to normal at once. BossMod's Auto-poms option can use one by itself: best turned off, full stacks are already taken care of."),
            new(NoteKind.Improved, "EchoAI's part of the overlay is calmer: a smooth line that turns red only from 30% risk, and a window that no longer changes height during fights."),
            new(NoteKind.Improved, "When EchoAI sees danger, a tank's short defensive and a spare instant potion can go in a little sooner. It's a small help, and it's still learning."),
        ]),
        new("0.1.63", "Around the traps, in a fight too", [
            new(NoteKind.Fixed, "In a fight, a monster behind possible traps: the way around them was found but never walked, and it kept throwing ranged attacks from where it stood. Now it walks there. Reported by a player."),
            new(NoteKind.Improved, "Fight recordings say where an attack is aimed and when a monster is stunned, asleep, bound or slowed, and no longer count damage given back to a monster as damage to you."),
        ]),
        new("0.1.62", "The short way out", [
            new(NoteKind.Fixed, "A dodge could leave a safe spot and run through the attack to get behind the monster. With no time for that it now takes the nearest way out."),
        ]),
        new("0.1.61", "Idle hands", [
            new(NoteKind.Fixed, "Warrior, on bosses: out of reach under Inner Release it stood there doing nothing. It now throws its axe until it's back in. Reported by a player."),
            new(NoteKind.Fixed, "A walk to the next room could end right on a known trap: it now ends clear of them. Reported by a player."),
            new(NoteKind.Improved, "Two attacks at once: the narrow safe place between them is found sooner."),
        ]),
        new("0.1.60", "Out of the way, on the move", [
            new(NoteKind.Fixed, "Two attacks at once: it stays clear of the first until it lands, then of the second."),
            new(NoteKind.Fixed, "Thrown by a knockback while leaving an area: it picks a new way out from where it lands."),
            new(NoteKind.Improved, "Tanks, on the deep floors: still inside a deadly area as it lands, the invulnerability goes up in the last second."),
            new(NoteKind.Fixed, "Standing still in the doorway between two rooms, and out of combat with nothing in the way: it moves on sooner."),
            new(NoteKind.Improved, "Effects that punish any movement or action (Pyretic): it stands completely still until they end."),
            new(NoteKind.Added, "Fight recordings also hold what the plugin chose to do and what it had at that moment, for EchoAI to learn from. EchoAI still only watches. Settings turn the recordings off."),
        ]),
        new("0.1.59", "Lessons from your reports", [
            new(NoteKind.Fixed, "A gaze and a ground attack together: it no longer looks away so long that the other one lands."),
            new(NoteKind.Fixed, "An open exit behind possible traps: from 90% HP it walks out instead of waiting for minutes."),
            new(NoteKind.Improved, "Tanks under Amnesia leave coffers with three or more monsters asleep around them."),
        ]),
        new("0.1.58", "Out of the dead ends", [
            new(NoteKind.Fixed, "Walking back and forth in one spot with possible traps on every way out: it gets out at once instead of starting over (thanks to a player's report)."),
            new(NoteKind.Fixed, "Answers to bug reports also reach those who sent them from an older version."),
        ]),
        new("0.1.57", "The dev has responded", [
            new(NoteKind.Added, "Answers to your bug reports: when there is one, \"The dev has responded\" shows in the overlay and the main window. Click it to read the answer and where your report stands."),
        ]),
        new("0.1.56", "Front, then behind", [
            new(NoteKind.Fixed, "Sewer Water: the second cone, behind the monster, is dodged too."),
            new(NoteKind.Fixed, "The HP you lose when a trap's transformation wears off is no longer blamed on a monster."),
        ]),
        new("0.1.55", "Safer bosses", [
            new(NoteKind.Fixed, "Bosses: tanks and melee no longer hold on to the boss for too long before moving to safety."),
            new(NoteKind.Improved, "Getting behind a monster no longer leads into another one's attack."),
            new(NoteKind.Fixed, "Circles that fall on the ground are left by their own middle, not the caster's."),
            new(NoteKind.Fixed, "The ally called by a demiclone is no longer counted as a monster, and nothing is learned from its spells."),
        ]),
        new("0.1.54", "Better dodges, safer tanks", [
            new(NoteKind.Fixed, "Tanks use their upgraded defensives past level 82 and 92."),
            new(NoteKind.Fixed, "Warriors no longer leap over a possible trap with Primal Rend."),
            new(NoteKind.Fixed, "Attacks that come in two parts: the bot no longer walks back in before the second one lands."),
            new(NoteKind.Improved, "When two attacks overlap, it picks the way out that is clear of both, or stuns one of them."),
            new(NoteKind.Improved, "Bosses up to floor 50: tanks and melee keep hitting until it's really time to move."),
            new(NoteKind.Improved, "Interrupts and stuns are saved for the attacks that need them, and only used in reach."),
            new(NoteKind.Fixed, "No more waiting in an empty room when possible traps surround the way on."),
            new(NoteKind.Fixed, "A trip out for potions always comes back with some."),
        ]),
        new("0.1.53", "Better footwork, fewer lost coffers", [
            new(NoteKind.Fixed, "The end of a run: the last floor counts as cleared as soon as its exit is used, and the duty is never left while the next floor is still loading."),
            new(NoteKind.Improved, "After the boss of floor 99 the bot looks harder for the way on to 100, where the run is completed."),
            new(NoteKind.Fixed, "A cone and a wide blast cast at the same time: the bot walks once to a spot safe from both, instead of turning back and forth between the two."),
            new(NoteKind.Fixed, "Coffers: some were given up without even a look, after another one couldn't be reached. Each coffer now gets its own try."),
            new(NoteKind.Improved, "A coffer waiting for a pomander to be used is opened before stopping to eat, and an empty room is left at once."),
            new(NoteKind.Improved, "Attacks that hit one half of the room and then the other: the bot takes the free side and crosses over for the second half."),
            new(NoteKind.Fixed, "Where the walking map has a gap, the bot walks straight on past it instead of standing there."),
        ]),
        new("0.1.52", "Tell us what went wrong", [
            new(NoteKind.Added, "\"Report a bug\", in the overlay and in Diagnostics: tell us what went wrong without leaving the game. The plugin's log goes with it unless you leave it out, without your character's name. Every report is read."),
            new(NoteKind.Fixed, "A coffer with a pomander you have three of: the bot uses one and opens it again to be back at three. It sometimes tried again too early and lost one."),
            new(NoteKind.Fixed, "Between fights the bot stood still under an attack cast on it from afar. Now it steps out at once, on every job."),
            new(NoteKind.Improved, "Floors without natural regen: the regen potion is used under 60% HP between fights, and jobs other than tanks pull pairs apart."),
            new(NoteKind.Fixed, "Demiclones aren't tried on floors that forbid them."),
            new(NoteKind.Fixed, "Changing the save slot while at the entrance counts at once. If the game refuses a slot four times in a row, the bot stops and says so."),
            new(NoteKind.Improved, "Tomestones: if Knightshopper hasn't been told to buy for this plugin, the settings and the start of a run say so and show where to allow it."),
        ]),
        new("0.1.51", "Coffers, the hoard and potions", [
            new(NoteKind.Improved, "EchoAI sees more of the fight and warns of more dangers. In the overlay its danger is a live line of the last minute, with what it's looking at. It still only watches."),
            new(NoteKind.Fixed, "The hoard counter goes up when the Accursed Hoard's coffer is opened, not when the hoard is found. The bot opens that coffer itself, before anything else on the floor."),
            new(NoteKind.Fixed, "A coffer with a possible trap on the way was given up for the whole floor. Now it's tried again from other places. One left because monsters slept around it is taken once they're gone."),
            new(NoteKind.Fixed, "A coffer with a pomander you're full on is left alone on floors where items are blocked. The bot kept trying to use one."),
            new(NoteKind.Fixed, "Silver coffers are still opened when your aetherpool is full: they can hold demiclones."),
            new(NoteKind.Changed, "Potions are bought between sets whenever fewer than 20 are left, in stacks of 20."),
            new(NoteKind.Improved, "A regen potion no longer goes over one that's still running. While resting, only one potion is used at a time."),
            new(NoteKind.Improved, "Warrior: under Bloodwhetting it uses AoE from two monsters up, to heal more."),
            new(NoteKind.Added, "Overlay: food and stat potions are among the buffs, with the time they have left."),
        ]),
        new("0.1.50", "EchoAI starts watching", [
            new(NoteKind.Added, "EchoAI, the plugin's own model: in every fight the overlay shows how likely your HP is to fall under 30% in the next ten seconds, why, and how its warnings turned out. It runs on your PC and for now only watches. The fight recordings you share train it, and the plan is to let it make decisions; Settings turn sharing off."),
            new(NoteKind.Improved, "Amnesia: Serenity is used in a fight too. With the exit open the last one is kept for a later floor."),
            new(NoteKind.Improved, "Resting after a fight: more kinds of bleeding and burning are recognised, and a regen potion is drunk at once."),
            new(NoteKind.Improved, "Coffers left for the traps around them are tried again after a Safety or a Sight."),
            new(NoteKind.Changed, "Floor reports also say which protomanders and demiclones you held when the floor began."),
        ]),
        new("0.1.49", "Demiclones at last", [
            new(NoteKind.Added, "Demiclones: the best one is called right before each boss. With all three held, the weakest goes to an ordinary floor, so silver coffers are opened again."),
            new(NoteKind.Added, "Overlay: the three demiclone slots, and the one used on this floor."),
            new(NoteKind.Fixed, "Under Lethargy casts take three times as long, and the bot left them at once. Now it keeps hitting and leaves near the end; defensives and potions wait too."),
            new(NoteKind.Fixed, "Two Acherons in the same fight: each one's blast held the interrupt back for the other's, so it never went out."),
            new(NoteKind.Fixed, "Demiclones are called a moment after the last action, or the game ignored it."),
            new(NoteKind.Improved, "Coffers: once the monsters are gone, the coffers left in a cleared room are opened when the set has time for them, not only when the floor does."),
            new(NoteKind.Added, "A trap map made by all players: every trap shown by Sight or stepped on is shared, and downloaded again every few hours."),
            new(NoteKind.Fixed, "The last floor is walked to its exit. Before, the bot left as soon as the last boss was down, which could have cost the title."),
            new(NoteKind.Fixed, "Stuns that were chosen but never went out."),
            new(NoteKind.Fixed, "Turned into an owlet or a toad by a trap with two or more monsters on you, the bot runs until it wears off instead of standing there. It also no longer wastes its tries at pomanders meanwhile."),
            new(NoteKind.Fixed, "Getting close to a monster to dodge a donut attack (the Dragon's Voice) goes round the known traps, like the other dodges."),
            new(NoteKind.Fixed, "Tanks interrupt a blast that fills the room before running from it, and step up to 6 yalms to reach the monster."),
            new(NoteKind.Fixed, "Interrupts and stuns the game dropped without a word are asked for again."),
            new(NoteKind.Fixed, "Walking a monster away from its sleeping neighbours no longer crosses a known trap on the first few steps."),
            new(NoteKind.Fixed, "The invulnerability isn't spent on a cast that was blamed for a death but has never done any damage. Casts are only remembered as deadly when they really were."),
            new(NoteKind.Improved, "Still losing health to poison, bleeding or burns after a fight: a regen potion at once, instead of resting against it."),
            new(NoteKind.Improved, "Silver coffers beside the exit wait for 85% health, as some of them blow up."),
            new(NoteKind.Improved, "The second Serenity is kept for the next floors when the exit is already open."),
            new(NoteKind.Improved, "A tank on floors nobody knows yet takes no more monsters at once than on the floors before."),
        ]),
        new("0.1.48", "Deep tank packs stay careful", [
            new(NoteKind.Changed, "Tanks on the deep floors (Palace from 101, Orthos from 31): where all players' packs lose more than 4% of the floors, "
                + "a pack is only taken with the big defensives ready, or one of them and potions to spare."),
        ]),
        new("0.1.47", "Tanks back to packs", [
            new(NoteKind.Fixed, "Tanks: two deaths on a set of ten floors, however long ago, switched packs off there for good. "
                + "It now goes by the share of floors lost: over one in ten means one monster at a time."),
        ]),
        new("0.1.46", "No more waiting behind possible traps", [
            new(NoteKind.Fixed, "Standing still for minutes with nothing left to fight, because every way on passed a few possible traps. "
                + "At 90% HP or more it now takes the way past the fewest of them."),
            new(NoteKind.Fixed, "Tanks: with two deadly casts at once, the stun no longer goes on the monster the interrupt has just stopped."),
            new(NoteKind.Improved, "Tanks: the invulnerability counts hits that take a fixed share of max HP in full, since Rampart doesn't make them smaller."),
        ]),
        new("0.1.45", "Who keeps switching VBM off?", [
            new(NoteKind.Fixed, "Another plugin that keeps switching VBM off made the character walk 3 yalms and stand still until the next check, 4 seconds later. "
                + "VBM now comes back on at once, and the chat names the loaded plugins that could be behind it."),
        ]),
        new("0.1.44", "Past the Dread Beast", [
            new(NoteKind.Fixed, "A Dread Beast in a room you have to cross, with the pylon still closed: the character turned back and circled the same rooms, up to 15 minutes on one floor. "
                + "Now it goes round the beast, wide enough not to be noticed, or behind its back."),
            new(NoteKind.Fixed, "The Orthos Rockfin's Aqua Spear (floors 51-60) kills in one hit unless a wall is in between: it's hidden from like Ecliptic Meteor."),
            new(NoteKind.Fixed, "Two minutes around the same spot with every way refused: straight on to the passage's room or the nearest monster, possible traps or not, instead of waiting for the hour to run out."),
        ]),
        new("0.1.43", "A trap map of our own", [
            new(NoteKind.Added, "When Palantir has no full trap map, the plugin adds the spots where players set off a trap in the shared recordings, 472 so far, "
                + "and passes them on to VBM. Connecting Palantir to its shared map is still much better: the chat tells you when it isn't."),
        ]),
        new("0.1.42", "Not looking? Go", [
            new(NoteKind.Improved, "A Dread Beast patrolling in front of the open Pylon is watched from a safe distance, and passed once it looks the other way or walks off. "
                + "Before, the plugin gave up waiting after two minutes and walked into it. Tested on recorded positions, not yet seen in a run: tell us how it goes."),
            new(NoteKind.Fixed, "The Orthos Acheron's Quake: the run out of its range starts at once. More than a second went on looking for the way, enough to die 1 yalm short."),
            new(NoteKind.Improved, "A monster that shrugs off a first stun gets no more, whatever the monster list says. The stun is kept for others."),
            new(NoteKind.Fixed, "The warning about a missing trap map also comes when Palantir knows only a few dozen spots: the shared map has about 200 or more."),
        ]),
        new("0.1.41", "What gets in the way", [
            new(NoteKind.Added, "Damage dealers are told at Start when they have too few Orthos Potions for a boss. In the shared recordings of floor 10 every win used "
                + "three or more, and every death had none. Tanks get past it without, up to floor 30, which gives the fragments to trade for them."),
            new(NoteKind.Changed, "Wrath Combo with its Auto-Rotation on now stops Start: it presses buttons on top of VBM's. Its combos alone are fine."),
            new(NoteKind.Changed, "The floor reports also say which plugins from a fixed list of ones that could get in the way are loaded, and no others, to find out "
                + "which should be off during a run."),
        ]),
        new("0.1.40", "Do you see the traps?", [
            new(NoteKind.Added, "A message in the chat when Palantir has no trap map to give: without it, known traps can't be avoided. It says what to check. "
                + "Nearly every harmful trap in the shared recordings was on a spot Palantir's map has."),
            new(NoteKind.Changed, "The floor reports also say how many trap spots Palantir knows, to find out why some installations step on far more traps than others."),
        ]),
        new("0.1.39", "Stand still and shoot", [
            new(NoteKind.Fixed, "Pulling a monster out of a group from range, casters, healers and ranged jobs kept walking into the group. They now really stand "
                + "still until the shot has landed."),
            new(NoteKind.Improved, "They only shoot once the monster is in sight, instead of waiting behind a wall."),
            new(NoteKind.Fixed, "A Red Mage halfway through its combo did nothing while its target was out of reach."),
        ]),
        new("0.1.38", "Out of the fire", [
            new(NoteKind.Added, "Safety net for damage dealers and healers: standing still in an attack marked on the ground that is about to land, you're now "
                + "walked out of it, no farther than needed."),
            new(NoteKind.Fixed, "Red Mage no longer uses Corps-a-corps: the dash went straight over known traps and into the reach of dangerous monsters."),
        ]),
        new("0.1.37", "Mind the Dread Beast behind you", [
            new(NoteKind.Fixed, "Ranged jobs, casters and healers no longer back up into a Dread Beast while fighting something else: the fight turns round as soon as "
                + "one is in sight, 25 yalms away."),
            new(NoteKind.Fixed, "Turning away from sleeping monsters stopped working while the monsters on you were transformed by a Protomander of Witching."),
            new(NoteKind.Fixed, "A death to a Dread Beast is put down to it, not to another monster of that fight."),
        ]),
        new("0.1.36", "Always fight back", [
            new(NoteKind.Fixed, "After looking for monsters in vain, VBM could stay paused: you then stood in a fight without attacking until the floor ended. "
                + "It's now always switched back on, and never left paused in a fight."),
        ]),
        new("0.1.35", "Out of the way", [
            new(NoteKind.Fixed, "While being moved away from sleeping monsters, you could stand still in an attack marked on the ground. Now VBM gets the "
                + "movement back at once to step out of it."),
            new(NoteKind.Fixed, "Silver coffers are left alone while a monster is being pulled, and opened after the fight: one blowing up takes 70% of your HP."),
        ]),
        new("0.1.34", "Moving when it matters", [
            new(NoteKind.Fixed, "Jobs that cast spells no longer stop to cast while running from an attack: moving comes first and breaks off the spell. "
                + "They could stand still several times on the way to cover."),
            new(NoteKind.Improved, "Red Mage heals itself with Vercure between fights."),
            new(NoteKind.Fixed, "With the Pylon open and VBM standing still, you walk there after 4 seconds instead of up to 30."),
        ]),
        new("0.1.33", "Around the Dread Beast", [
            new(NoteKind.Fixed, "A walk to the Pylon no longer passes right by a Dread Beast when there's no Protomander of Storms: it goes to another room "
                + "and tries again once the beast has moved on. Only when the beast stays there for a long time does it go past."),
            new(NoteKind.Fixed, "No more walking back and forth when what's left to fight is behind a Dread Beast."),
            new(NoteKind.Fixed, "A floor could go missing from the run history when its file was being read at that moment."),
        ]),
        new("0.1.32", "Keep the last Dread", [
            new(NoteKind.Fixed, "The last Protomander of Dread is no longer spent to catch up on time early in a set: it's kept for an emergency "
                + "until 25 minutes are left."),
            new(NoteKind.Improved, "Tanks and melee stun the Orthos Spriggan's Haste (floors 42-45), after which it hits far harder."),
            new(NoteKind.Improved, "Monsters asleep on the way to the Pylon are still pulled one at a time when the run is only a little behind schedule."),
        ]),
        new("0.1.31", "Nothing spent twice", [
            new(NoteKind.Fixed, "A boss is no longer fought as a dreadnaught when a Protomander of Dread from the floor before is still "
                + "running: it did next to no damage there and couldn't drink potions."),
            new(NoteKind.Improved, "Once everything on you is transformed by a Protomander of Witching, no Steel, Storms or Dread is spent on it as well."),
            new(NoteKind.Improved, "With a single monster on you, the emergency Storms and Dread wait until HP is under 40%."),
            new(NoteKind.Improved, "Between fights a Hyper-Potion is drunk only with ten or more in the bag, or where HP doesn't come back "
                + "on its own. The rest are kept for fights."),
        ]),
        new("0.1.30", "Never two at once", [
            new(NoteKind.Improved, "Jobs other than tanks pull pairs apart too, not just groups of three. In recorded floors, having two monsters on you at once "
                + "was several times deadlier than having one."),
            new(NoteKind.Fixed, "A monster that couldn't be pulled on its own is tried again after each kill, instead of being given up for the whole floor."),
            new(NoteKind.Fixed, "A monster that walks off while you're pulling it is followed."),
        ]),
        new("0.1.29", "Clear the way out", [
            new(NoteKind.Fixed, "With the Pylon open, a group asleep on your way to it, or to a coffer next to it, is pulled apart one monster at a time. "
                + "Tanks taking packs still walk through."),
            new(NoteKind.Fixed, "With the Pylon open but out of sight, you no longer stand still: you walk to where the map says it is."),
            new(NoteKind.Fixed, "No more going back and forth in a doorway between a coffer to leave alone and the way out."),
            new(NoteKind.Fixed, "A possible trap right on the way to a group no longer means walking into all of it: pulling one out is tried again a little further on."),
        ]),
        new("0.1.28", "No items, no company", [
            new(NoteKind.Fixed, "On floors that block potions and protomanders, two monsters asleep close together are pulled apart too. It used to take three or more, "
                + "and pairs woke up together."),
            new(NoteKind.Improved, "On those floors, jobs other than tanks and healers rest up to 95% HP before each fight."),
            new(NoteKind.Fixed, "No potion is drunk on the way to cover from a big attack like Ecliptic Meteor: only when there's no cover in reach."),
            new(NoteKind.Fixed, "A ranged pull refused because of a wall: you walk on until you see the monster instead of trying again from the same spot."),
        ]),
        new("0.1.27", "One at a time", [
            new(NoteKind.Fixed, "With two or more monsters asleep right by the open Pylon, jobs other than tanks pull them one at a time before stepping on. "
                + "It used to wake them all at once."),
            new(NoteKind.Fixed, "Too close to a group to pull one monster out of it, you step back to where it can be done instead of walking into all of them."),
            new(NoteKind.Improved, "Fight recordings also hold the hits you take and the skills and items you use. Still no names and no other players, "
                + "and \"Share fight recordings\" in Settings turns them off."),
        ]),
        new("0.1.26", "Let sleeping beasts lie", [
            new(NoteKind.Fixed, "Dread Beasts: you turn away from one before it notices you, or back off until it has moved on. Exploring used to walk right "
                + "up to them, and nobody survived it."),
            new(NoteKind.Fixed, "Storms waits until the Dread Beast is fighting you. Used earlier, it healed back to full before you got there."),
            new(NoteKind.Added, "Melee and physical ranged jobs use Arm's Length, Feint (melee) and Dismantle (Machinist) against auto-attacks, which are "
                + "most of the damage they take. Under Arm's Length monsters hit every 3.6 seconds instead of 3."),
            new(NoteKind.Improved, "Melee jobs rest between fights up to 80% HP instead of 95%, except on deep floors."),
            new(NoteKind.Improved, "Bloodbath goes up when there's HP to win back and enough of the fight left, no longer on a monster about to die."),
        ]),
        new("0.1.25", "Round the wall", [
            new(NoteKind.Fixed, "Running out of a big attack, a wall in the way no longer leaves you standing in it: you go round, "
                + "when there's time to get out before it lands."),
        ]),
        new("0.1.24", "Lessons from every fight", [
            new(NoteKind.Added, "Fight recordings, on by default: with each floor's report goes a small recording of its fights (about 6 KB): where you and the "
                + "monsters stood, casts, HP and the effects on you. No names, no other players. Dodges, pulls and boss fights get better from them. "
                + "\"Share fight recordings\" in Settings turns them off, and with \"Share anonymous stats\" off nothing is sent."),
            new(NoteKind.Fixed, "Coffers right next to you or next to the way out are opened on slow floors too. After 3 minutes on a floor they were all "
                + "left behind, which cost DPS the most."),
            new(NoteKind.Fixed, "On the way to the Pylon, you stop for a coffer in reach instead of walking past it."),
            new(NoteKind.Fixed, "Traps shown by a Sight are walked around with room to spare."),
            new(NoteKind.Improved, "Under Lethargy a big attack like Self-detonate takes 30 seconds: you keep fighting and take cover only near its end."),
        ]),
        new("0.1.23", "Stay in cover", [
            new(NoteKind.Fixed, "In cover from a big attack like Ecliptic Meteor, VBM no longer walks you back out before it goes off."),
            new(NoteKind.Fixed, "The target no longer flickers on the way to an Accursed Hoard or the Pylon: VBM kept taking one the plugin had just let go."),
            new(NoteKind.Fixed, "An Accursed Hoard with no trap-free way to it is looked at again from further on, instead of being given up for the whole floor."),
            new(NoteKind.Fixed, "Hyper-Potions drunk in the middle of an attack are counted."),
            new(NoteKind.Added, "A \"More plugins\" page: the other deep dungeon plugins, the engine they share, and what donations go towards."),
        ]),
        new("0.1.22", "Ready in a moment", [
            new(NoteKind.Added, "Overlay: a thin bar under a potion's name fills up while it recharges, and goes away once it's ready."),
            new(NoteKind.Added, "The plugin site counts the runs going on right now. The plugin tells it when yours starts or stops and every 2 minutes in between, "
                + "with a random id and nothing about your character. \"Share anonymous stats\" turns it off."),
        ]),
        new("0.1.21", "Potions that last", [
            new(NoteKind.Fixed, "VBM no longer drinks your Orthos Potions. On every job but tanks it had one each time HP fell under 60%, however few "
                + "were left, and they were gone before the deep floors. AutoOrthos alone decides now; Hyper-Potions work as before."),
            new(NoteKind.Fixed, "Fights on the way to an Accursed Hoard no longer use up the time given to reach it, so fewer are left behind."),
            new(NoteKind.Improved, "With run sharing on, a boss kill or the end of a run reaches the site within half a minute instead of about five."),
        ]),
        new("0.1.20", "Through the open doors", [
            new(NoteKind.Fixed, "Walking to the Pylon, a coffer or a monster: when the way goes through a corridor this floor has closed, it's planned "
                + "again through the open doors. You could stand still for up to two minutes with the Pylon already open."),
            new(NoteKind.Fixed, "Closed in between possible traps, they're ignored only to get out: they count again as soon as a fight starts. "
                + "A landmine could hit you in the middle of it."),
            new(NoteKind.Fixed, "An Accursed Hoard dug up during a fight or a transformation is done with. You no longer walk back to where it was."),
            new(NoteKind.Fixed, "Dread waits until the Accursed Hoard in sight is dug up, and a DPS uses a spare one only with three monsters or more nearby."),
            new(NoteKind.Improved, "Where the Pylon is before it's in sight: worked out from the floor's doors, no longer about 50 yalms off."),
            new(NoteKind.Improved, "Up to floor 30 with 80% HP or more, the way past the fewest possible traps is taken at once when there's no other."),
        ]),
        new("0.1.19", "Two runs, and Lethargy where it works", [
            new(NoteKind.Added, "A title run in each save slot. Starting on another job no longer deletes the saved run: the new one begins in the other "
                + "slot, once you agree to that slot being reset. Back on the first job, Start carries on from its floor."),
            new(NoteKind.Fixed, "Lethargy is no longer used on bosses: they attack as fast with it. Other monsters attack every 9 seconds instead of 3, "
                + "so from floor 21 it goes to dangerous monsters, to packs when there's no Witching, and to a floor's start with a spare one."),
            new(NoteKind.Added, "A DPS with two Dreads or more uses a spare one on a floor's kills, from floor 21. The last one is kept."),
            new(NoteKind.Improved, "Up to floor 30, standing still between possible traps ends at the second stop in the same place, and the way past the "
                + "fewest of them is taken at once when there's no other."),
        ]),
        new("0.1.18", "One Acheron at a time", [
            new(NoteKind.Fixed, "Quake (Orthos Acheron, floors 41-44) takes all your HP, and the interrupt comes back only as fast as one Acheron casts it. "
                + "With two of them around, no more monsters are pulled in."),
            new(NoteKind.Fixed, "The interrupt is kept for casts like Quake while a monster that has one is in the fight."),
            new(NoteKind.Improved, "Quake with the interrupt on cooldown: running behind a wall or out of its range uses all the time the cast leaves."),
        ]),
        new("0.1.17", "A longer way round", [
            new(NoteKind.Fixed, "Turning round near sleeping monsters goes farther. Short turns left you back at the same spot seconds later, "
                + "again and again."),
            new(NoteKind.Fixed, "With the Pylon open, turning round never takes you away from it."),
        ]),
        new("0.1.16", "Mind who's behind you", [
            new(NoteKind.Added, "Ranged jobs, casters and healers no longer back up into sleeping monsters: near one's reach they turn round, "
                + "to a clear spot still in range of the target."),
            new(NoteKind.Improved, "Dodges go to the side without sleeping monsters when the cast leaves time for it."),
            new(NoteKind.Improved, "A DPS kills what it meets until the Pylon opens. The monsters it skipped used to join the next fight."),
            new(NoteKind.Fixed, "Hyper-Potions on bosses: a Gemdraught at the start shares their cooldown and kept them out for most of the fight."),
            new(NoteKind.Fixed, "Item Penalty: with two Protomanders of Serenity or more, one lifts it on any floor. Without, it's one monster at a time."),
            new(NoteKind.Fixed, "Every place where a wall stopped a walk is remembered, so the next way round is a different one."),
        ]),
        new("0.1.15", "Round the wall, not into it", [
            new(NoteKind.Fixed, "Ecliptic Meteor (Orthos Behemoth, floors 5-9): the way to cover is worked out step by step round the walls, through a "
                + "door into the next room if need be, or out of its range. It ran into walls and got you killed. Quake and Self-detonate too."),
            new(NoteKind.Fixed, "A walk to the Pylon or a coffer stopped by a wall looks for a way round it, instead of trying the same way again and again."),
            new(NoteKind.Fixed, "No Orthos Potion before a hit that takes all your HP: it changed nothing."),
            new(NoteKind.Added, "With the Pylon open, a coffer with no monster around it is opened when it's a short detour."),
            new(NoteKind.Improved, "Attacked on the Pylon with the transference already under way: you stay on it and fight from there."),
        ]),
        new("0.1.14", "Not back into it", [
            new(NoteKind.Fixed, "Pulling a fight away from sleeping monsters no longer walks you through a cast, like the Orthos Dahak's the Look. "
                + "It killed ranged jobs on the first floors."),
            new(NoteKind.Fixed, "Casts that only scratch a tank are no longer taken as harmless on the other jobs."),
            new(NoteKind.Fixed, "Hiding from Quake and the like: only cover you can reach in time, going round walls and possible traps on the way."),
            new(NoteKind.Improved, "Overlay: Hyper-Potions have a tile of their own, next to the Orthos Potions."),
        ]),
        new("0.1.13", "Standing in the right place", [
            new(NoteKind.Fixed, "Floor 40, Twintania's Clone: Turbine throws you even with Arm's Length, so it's no longer spent on it. "
                + "You wait near the middle instead, where it can't throw you onto the edge or through a Biting Wind."),
            new(NoteKind.Fixed, "Getting out of one monster's area no longer walks into or along another's."),
            new(NoteKind.Improved, "The Orthonaga's Cursed Gaze only reaches its front: you step to its side, and keep fighting if you're already there."),
            new(NoteKind.Improved, "Traps shown by Sight are passed closer, with fewer long ways round."),
        ]),
        new("0.1.12", "Fewer traps, fewer explosions", [
            new(NoteKind.Fixed, "Time spent hitting a monster no longer counts as being stuck. More than half of the \"stuck\" walks came "
                + "from that, and some of them went over possible traps."),
            new(NoteKind.Fixed, "Getting behind a monster casting a cone goes past the fewest possible traps, from three distances."),
            new(NoteKind.Fixed, "Silver coffers stay closed during a fight, and below 85% HP: one can blow up for 70% of your HP."),
            new(NoteKind.Fixed, "With no monster in sight, a place it can't reach is given up at once. It could stand still for minutes "
                + "asking for the same way."),
        ]),
        new("0.1.11", "Over the low ones", [
            new(NoteKind.Fixed, "Stopped by something low, like the foot of a staircase, it jumps over it. On floor 9 it could stay "
                + "stuck there for minutes."),
            new(NoteKind.Improved, "Stopped by something solid the navmesh doesn't know, it remembers the place and plans a way round it."),
        ]),
        new("0.1.10", "No more waiting at a closed Pylon", [
            new(NoteKind.Fixed, "With nothing left to fight nearby and the Pylon still closed, it goes on to a room it hasn't seen. "
                + "Before, it could stand there until the hour ran out."),
            new(NoteKind.Fixed, "Cover from Ecliptic Meteor and the like comes before stepping out of smaller blasts."),
            new(NoteKind.Fixed, "Hiding spots are judged from the ground you stand on, not from inside the mound under it."),
            new(NoteKind.Improved, "The Pylon's place is guessed from Orthos's own room size, so the way there is chosen better."),
        ]),
        new("0.1.9", "Off to cover at once", [
            new(NoteKind.Fixed, "Running to cover starts at once. It used to wait up to most of a second behind the paths being compared."),
            new(NoteKind.Fixed, "That wait was sometimes taken for a wall in the way, and good hiding spots were given up for it."),
        ]),
        new("0.1.8", "Straight to cover", [
            new(NoteKind.Fixed, "Running to cover: a better hiding spot found a moment after setting off is now walked to. Before, the "
                + "run went on to the first one and turned back too late: it had a part in deaths on floors 7 and 43."),
            new(NoteKind.Fixed, "On slopes, a hiding spot has to be covered at its own height, not at the height you start from."),
            new(NoteKind.Fixed, "No protomander on the way to cover: using one stops you for a second or more."),
        ]),
        new("0.1.7", "Staying in cover", [
            new(NoteKind.Fixed, "Hiding from Quake, Self-detonate and the like: cover is no longer left because another monster's cone "
                + "or line is on you, unless the new spot is safe from both or there's time to come back. 0.1.6 made this worse."),
            new(NoteKind.Fixed, "Pulling a fight away from sleeping monsters goes past no wall and no possible trap."),
            new(NoteKind.Fixed, "No more running from a cast your interrupt is already stopping, sometimes over a trap."),
            new(NoteKind.Fixed, "From floor 31 on, tanks use their invulnerability when a room-wide attack catches them in the open."),
            new(NoteKind.Improved, "Hiding spots with a walk past no possible trap come first."),
            new(NoteKind.Improved, "The set's clock expects a longer boss fight when there's no Strength for it."),
        ]),
        new("0.1.6", "Gazes among other attacks", [
            new(NoteKind.Fixed, "Turning away from a gaze never steps into another monster's circle, line or cone (the Orthos Shabti's "
                + "Death's Door kills in one hit), and one already on you is walked out of, back still turned."),
            new(NoteKind.Fixed, "From floor 31 on, no marked attack is treated as harmless just because it never hit you."),
            new(NoteKind.Fixed, "A big hit is remembered for the attack you stood in, not for another one ending at the same moment."),
            new(NoteKind.Improved, "The Orthoiksalion's Tailwind (another monster hits twice as hard for a minute) gets stunned when "
                + "possible, and the monster it lands on dies first."),
        ]),
        new("0.1.5", "Dodges that know the walls", [
            new(NoteKind.Fixed, "Dodges no longer run into walls. Corridors closed on this floor are known from the start, and so are "
                + "the walls that stop you without blocking the view."),
            new(NoteKind.Fixed, "Blasts are stepped out of by their real size, in whichever direction is open, instead of running "
                + "twice as far as needed."),
            new(NoteKind.Fixed, "No more stop and go out of Electromagnetism, or rocking on the edge of a blast."),
            new(NoteKind.Fixed, "A circle landing on you while you look away from a gaze (the Brobinyak's Body Slam) is walked out of, "
                + "back still turned."),
            new(NoteKind.Fixed, "Paths through open corridors are no longer given up as blocked."),
            new(NoteKind.Fixed, "Silver coffers wait for the end of the fight: an exploding one takes 70% of your HP."),
            new(NoteKind.Improved, "Self-detonate and Ecliptic Meteor: cover is picked by the real walk to it, or you run out of range. "
                + "Tanks use their invulnerability when caught in the open."),
            new(NoteKind.Improved, "The nine floors before a boss leave as much of the hour as that boss took you before."),
        ]),
        new("0.1.4", "Hoard sacks", [
            new(NoteKind.Added, "The Accursed Hoard's Bronze, Silver and Gold-tinged Sacks are taken to Valeroine, next to Khatun, "
                + "between runs. Needs 2 free inventory slots; the switch is in the campaign settings."),
        ]),
        new("0.1.3", "Safer dodges from floor 31 on", [
            new(NoteKind.Fixed, "Cones out of a monster's back (the Bergthurs's Elbow Drop) are dodged from the front. The dodge "
                + "used to walk right into them."),
            new(NoteKind.Fixed, "A circle landing on you during a dodge (the Huwasi's Boulder Toss) is stepped out of first."),
            new(NoteKind.Fixed, "A hiding spot with a wall in the way is given up for another one."),
            new(NoteKind.Fixed, "Waiting clear of a cast no longer counts as being stuck, which walked you back into it."),
            new(NoteKind.Fixed, "Interrupts and stuns wait for the previous action to finish, so the game no longer drops them."),
            new(NoteKind.Improved, "Several casts at once, like two chimeras' Voices, are dodged to one spot safe from all of them."),
            new(NoteKind.Improved, "When every way out crosses a trap shown by Sight, a small hit is taken instead."),
            new(NoteKind.Improved, "One protomander per pack: Storms alone on four or more monsters when there's one to spare, "
                + "not a Witching first."),
            new(NoteKind.Added, "Arm's Length or Surecast against Twintania's Clone's Turbine on floor 40."),
        ]),
        new("0.1.2", "Traps seen, packs survived", [
            new(NoteKind.Fixed, "After a Protomander of Sight the landmines and the other traps shared with the Palace are recognised. "
                + "Only the owlet trap was, so walks went straight over the rest."),
            new(NoteKind.Fixed, "Dodges go round known trap spots when there's a clear way out."),
            new(NoteKind.Fixed, "Protomanders used in the middle of a fight no longer get dropped by the game right after another action."),
            new(NoteKind.Fixed, "Heading for the Pylon, it no longer starts a fight with a sleeping monster as the last one dies."),
            new(NoteKind.Fixed, "The Orthoknight's blast after Electromagnetism is stepped out of even when immune to the pull."),
            new(NoteKind.Improved, "Hyper-Potions go by how many are in the bag: with ten or more, drunk under 80% HP in a fight and "
                + "under 70% while recovering. The last two are kept for half HP."),
            new(NoteKind.Improved, "From floor 31 a spare Steel and a spare Strength are used for the packs; the last of each stays for the boss."),
            new(NoteKind.Improved, "Tanks with plenty of Hyper-Potions keep pulling packs with one big defensive ready."),
            new(NoteKind.Fixed, "A death is put down to the monster whose cast landed, not the one being hit."),
        ]),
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
