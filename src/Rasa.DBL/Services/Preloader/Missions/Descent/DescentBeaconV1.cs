using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentBeaconV1
    {
        private const uint Mission = 1467, Tick = 820023;
        private static readonly ScenePosition[] Switches =
        {
            new(-573.07f, 715.13f, 83.07f),  // Virgil
            new(544, 470.15f, 302.7f),      // Mal Dys Upper
            new(259.2f, 333.1f, 54.4f),     // Mal Dys Lower
            new(105.6f, 240.75f, 208)       // Drill
        };

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Tick, "Field Sergeant Tick", 9705, 510159, 124, 382.6, 588.1);
            var m = new DescentMissionDataV1(db, Mission, "Beacon in the Night", 13048, Tick, Tick, 45);
            m.Reward(140000, 7050, new uint[] { 11964, 12064, 12004, 48374 });
            m.Objective(1, 13163, 13164, 0, MissionObjectiveState.Incomplete, counterTextId: 13165);
            m.Transition(1);
            // All switches emit the same result. Only the first activation counts.
            m.Scenario(1, "Beacon activated", 1);
            m.Progress(1, MissionProgressEventKind.ScenarioEvent, 1, 1, counter: 1);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            var scene = AbyssObjectivesV1.Sequence(2047);
            for (uint id = 1; id <= Switches.Length; id++)
            {
                var at = Switches[id - 1];
                var role = $"beacon-{id}";
                m.Indicator(1, id, at.X, at.Y, at.Z, 5);
                scene.Actors[role] = new SceneActorDefinition(role, SceneActorKind.Object, 7468, at,
                    InitialObjectState: 55, OwnerOnly: true, UseAction: new SceneObjectAction(Mission, 1, id, 1));
                scene.Sequences[0].World.Add(new EnsureActorIntent($"create-{role}", role));
                var activation = new SceneSequenceDefinition
                {
                    World = { new TransitionObjectStateIntent($"flip-{role}", role, 56) },
                    Signals = { new SceneMissionSignal(Mission, 1, 1) }
                };
                for (uint other = 1; other <= Switches.Length; other++)
                    activation.World.Add(new SetInteractionIntent($"disable-{id}-{other}", $"beacon-{other}", false));
                scene.Sequences[id] = activation;
            }
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1467",
                "13048-13052. 13163-13165 one beacon at any resonator. Tick 9705. Switch 7468 argument 1 states 55/56.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Beacon_in_the_Night",
                "Field Sergeant Tick, 140000 XP, 7050 credits and four weapon choices. Wiki requirement 46 differs from MMO DB level 45.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentBeaconV1",
                "ESTIMATE. Level 45, independent offer. Tick modeled on Chen at Antaeus Hollow. Personal 7468 at each named resonator independent of capture. Weapon templates including cryogenic grenade launcher for RPG.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("DELETE FROM creature_appearance WHERE id=820023;");
            db.Sql("DELETE FROM spawnpool WHERE id=820023;");
            db.Sql("DELETE FROM creature WHERE id=820023;");
        }
    }
}
