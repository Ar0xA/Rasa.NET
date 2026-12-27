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
    public static class DescentArtifactKitsV1
    {
        private const uint Mission = 1463, Yardley = 820016, Shard = 111192, Opened = 1, Tally = 1001;
        private static readonly ScenePosition[] Kits =
        {
            new(-527.9f, 597.6f, 439.2f),
            new(-550.4f, 601.68f, 430.64f),
            new(-543.33f, 605.07f, 419.73f),
            new(-538.9f, 596.55f, 366.6f),
            new(-478, 599.44f, 449.68f),
            new(-474.53f, 599.2f, 458),
            new(-476.53f, 600.07f, 472.13f),
            new(-511, 598.2f, 470.6f),
            new(-539.6f, 599.6f, 462.13f),
            new(-530.4f, 597.35f, 463)
        };

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Yardley, "Curator Yardley", 9543, 510159, -517.8, 597.1, 441.7);
            var m = new DescentMissionDataV1(db, Mission, "Pieces of History", 13028, Yardley, Yardley, 46);
            m.Reward(130000, 6900, new uint[] { 33749, 24364, 39876, 19693 });
            m.Objective(1, 13950, 13951, 0, MissionObjectiveState.Incomplete);
            // Native objective 13950 has no counter text. Keep the distinct result set internal.
            m.Objective(Tally, 13950, 13951, 1, MissionObjectiveState.Incomplete, required: false);
            m.Transition(Tally);
            m.Transition(1);
            m.ObjectiveState(1, Tally, MissionObjectiveState.Completed);
            m.Scenario(Opened, "Distinct artifact kits opened", 10);
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.HiddenObjectiveIds = new() { Tally };
            scene.Items = new()
            {
                new MissionItemBinding("shards", Shard, MissionItemScope.AssignmentIssued, 10,
                    MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove,
                    TurnInQuantity: 10)
            };
            for (uint id = 1; id <= Kits.Length; id++)
            {
                var at = Kits[id - 1];
                var role = $"artifact-kit-{id}";
                m.Indicator(1, id, at.X, at.Y, at.Z, 5);
                m.Progress(Tally, MissionProgressEventKind.ScenarioEvent, id, 10, counter: Opened, trigger: id);
                scene.Actors[role] = new SceneActorDefinition(role, SceneActorKind.Object, 7112, at,
                    InitialObjectState: 200, NameOverrideId: 176, OwnerOnly: true,
                    UseAction: new SceneObjectAction(Mission, 1, id, 3));
                scene.Sequences[0].World.Add(new EnsureActorIntent($"create-{role}", role));
                scene.Sequences[id] = new SceneSequenceDefinition
                {
                    Character = { new IssueMissionItemIntent($"take-{role}", Mission, "shards", Shard, 1) },
                    World =
                    {
                        new TransitionObjectStateIntent($"open-{role}", role, 201),
                        new SetInteractionIntent($"disable-{role}", role, false)
                    },
                    Signals = { new SceneMissionSignal(Mission, Opened, id) }
                };
            }
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1463",
                "13029 and 13030 ten shards from abandoned kits for Yardley. 13950/13951. DESCENT_ARTIFACT_KITS 176. Shard class 26449. Usabledata 7112 argument 3, 200 to 201.");
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentArtifactKitsV1",
                "ESTIMATE. Independent offer at Yardley. Fort model, positions, one shard per personal 7112 crate. Level 46, 130000 XP, 6900 credits and 1340 armor as in 1405.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            foreach (var table in new[] { "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id={Yardley};");
        }
    }
}
