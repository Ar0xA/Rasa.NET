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
    public static class DescentDistractionV1
    {
        private const uint Mission = 1557, Hologram = 820045, Refuge = 2156, Tally = 2;

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Hologram, "Holographic Eloh", 9078, 820044, -129, 2.18, 3);
            db.Sql("UPDATE creature SET class_id=26713 WHERE id=820045;");
            db.Sql("UPDATE spawnpool SET map_context_id=2156 WHERE id=820045;");
            var m = new DescentMissionDataV1(db, Mission, "Pretty Distraction", 14111, Hologram, Hologram, 45);
            m.Reward(0, 4800, new uint[] { 123197, 123002, 123272, 123147 });
            m.Objective(1, 14192, 14193, 0, MissionObjectiveState.Incomplete);
            m.Area(1, Refuge, -101, 11, 65, 4, 2);
            m.Indicator(1, 1, -101, 11, 65, 4, Refuge);
            m.Transition(1);
            m.EnterArea(1, 1);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            // Entry is the only client objective. Keep each reliquary usable once until hand-in.
            m.Objective(Tally, 14192, 14193, 1, MissionObjectiveState.Incomplete, required: false);
            m.Transition(Tally);
            m.Scenario(1, "Optional reliquaries opened", 2);
            var scene = AbyssObjectivesV1.Sequence(Refuge);
            scene.HiddenObjectiveIds = new() { Tally };
            Reliquary(1, new(-103, 10.97f, 63));
            Reliquary(2, new(-99, 11.01f, 65));

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1557",
                "14111-14115 and 14192-14193. Backtrack and enter the hidden room. Holographic Eloh 9078, small hologram 26713. Reliquary 10308 states 200 and 201.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Pretty_Distraction",
                "No prerequisite, Eloh Hologram, two reliquaries, return to hologram. XP None, 4800 credits and four level 45 recipe labels.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentDistractionV1",
                "ESTIMATE. Level 45, projector and side alcove positions, radius and height. Independent owner-only reliquaries with argument 1 and no extra loot. One matching grade 5 module in place of unavailable recipes.", 0.3);
            m.Enable(scene);

            void Reliquary(uint id, ScenePosition at)
            {
                var role = $"reliquary-{id}";
                m.Progress(Tally, MissionProgressEventKind.ScenarioEvent, id, 2, counter: 1, trigger: id);
                scene.Actors[role] = new SceneActorDefinition(role, SceneActorKind.Object, 10308, at,
                    InitialObjectState: 200, OwnerOnly: true, UseAction: new SceneObjectAction(Mission, Tally, id, 1));
                scene.Sequences[0].World.Add(new EnsureActorIntent($"place-{role}", role));
                scene.Sequences[id] = new SceneSequenceDefinition
                {
                    World =
                    {
                        new TransitionObjectStateIntent($"open-{role}", role, 201),
                        new SetInteractionIntent($"disable-{role}", role, false)
                    },
                    Signals = { new SceneMissionSignal(Mission, 1, id) }
                };
            }
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            foreach (var table in new[] { "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id={Hologram};");
        }
    }
}
