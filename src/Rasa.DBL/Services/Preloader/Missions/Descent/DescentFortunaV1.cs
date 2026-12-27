using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentFortunaV1
    {
        private const uint North = 510153, Fortuna = 510156, Merrick = 510155, Opponent = 820020;

        public static void Up(MigrationBuilder db)
        {
            db.Sql(Sql.Creature(Opponent, "Fortuna Corman - escape", 6340, 47, 7600, 9331, 0));
            db.Sql(Sql.Stat(Opponent, 7600, 340));
            db.Sql($"INSERT INTO creature_appearance (id,slot_id,class_id,color) SELECT {Opponent},slot_id,class_id,color FROM creature_appearance WHERE id={Fortuna};");

            var m = new DescentMissionDataV1(db, 1466, "Betrayal of Fortuna", 13043, North, Merrick, 47);
            m.Prerequisite(1471);
            m.FlagPrerequisite(1464001, 2, "Delivered the package to North", 2);
            m.LevelPrerequisite(47, 3);
            m.Reward(130000, 9400, new uint[] { 122033, 122031, 122032, 122037 });
            m.Objective(2, 13376, 13377, 0, MissionObjectiveState.Incomplete);
            m.Objective(1, 13371, 13372, 1, MissionObjectiveState.Inactive, 13373);
            m.Transition(2);
            m.Conversation(2, 1460);
            m.Indicator(2, 2, 545, 417.6, 164, 5);
            m.Action(2, 1, MissionActionKind.RevealObjective, targetObjective: 1);
            m.Action(2, 2, MissionActionKind.ActivateObjective, targetObjective: 1, state: MissionObjectiveState.Incomplete);
            m.Scenario(21, "Fortuna flees", 0);
            m.Action(2, 3, MissionActionKind.StartScenario, scenario: 21);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.CreatureKilled, Opponent, 1, counter: 0);
            m.Indicator(1, 1, 545, 417.6, 164, 5);
            m.FailOnDeadline(1, 30, transition: 2);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1466",
                "13043-13047. Deliver the message (13376) to package 1460, reply 13378. Eliminate Fortuna (13371), counter 13373.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna",
                "North after 1471. Fortuna runs without fighting. 30 seconds. Retry and reward at Merrick, 9400 credits, four armor choices.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentFortunaV1",
                "ESTIMATE. Level 47 gate. Personal copy, 7600 HP, 340 armor, corridor route at 3 m/s. XP as 1539. Armor templates 122033, 122031, 122032, 122037.", 0.3);

            // Run down the ramp into the west corridor, keeping clear of both local pads.
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.Script = "descent.fortuna";
            scene.RetryAtReceiver = true;
            ScenePosition[] route =
            {
                new(545, 417.6f, 164), new(526.8f, 416, 192.8f), new(526.8f, 415.2f, 195.6f),
                new(530.4f, 412.8f, 201.6f), new(539.2f, 410, 204), new(540.8f, 409, 207.2f),
                new(540.8f, 408.6f, 208.4f), new(531.2f, 407.8f, 214.4f), new(527.6f, 408, 216),
                new(514.8f, 409.2f, 219.2f), new(513.2f, 409.4f, 219.6f), new(499, 410, 221)
            };
            scene.Routes["escape"] = new SceneRoute("escape",
                System.Array.ConvertAll(route, point => new SceneWaypoint(point)), Speed: 3);
            scene.Dialogue = new() { new(2, 1460, 1, transitionId: 1, sourceCreatureId: Fortuna) };
            scene.Actors["fortuna"] = new SceneActorDefinition("fortuna", SceneActorKind.Creature, Opponent,
                route[0], Orientation: 0, InitiallyInteractable: false,
                OwnerOnly: true, ReplacesPublicSpawnId: Fortuna, ReplaceWhilePresent: true,
                GameplayPolicy: new ActorGameplayPolicy
                {
                    RewardScenarioKills = true, TrackParticipation = true,
                    Loot = new AuthoredLootProfile(System.Array.Empty<LootDrop>())
                });
            scene.Sequences[21] = new SceneSequenceDefinition
            {
                World =
                {
                    new EnsureActorIntent("refusal", "fortuna"),
                    new RunRouteIntent("flee", "fortuna", "escape")
                }
            };
            scene.DefeatSequences = new() { ["fortuna"] = 22 };
            scene.Sequences[22] = new SceneSequenceDefinition
            {
                World = { new RemoveActorIntent("restore-speaker", "fortuna") }
            };
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, 1466);
            db.Sql($"DELETE FROM creature_appearance WHERE id={Opponent};");
            db.Sql($"DELETE FROM creature_stat WHERE id={Opponent};");
            db.Sql($"DELETE FROM creature WHERE id={Opponent};");
        }
    }
}
