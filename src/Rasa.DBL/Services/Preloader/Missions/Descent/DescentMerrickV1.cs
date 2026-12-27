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
    public static class DescentMerrickV1
    {
        private const uint Fortuna = 510156, Merrick = 510155, Opponent = 820019;

        public static void Up(MigrationBuilder db)
        {
            db.Sql(Sql.Creature(Opponent, "Commander Merrick - confrontation", 3846, 47, 14500, 9333, 678102));
            db.Sql(Sql.Stat(Opponent, 14500, 340));
            db.Sql($"INSERT INTO creature_appearance (id,slot_id,class_id,color) SELECT {Opponent},slot_id,class_id,color FROM creature_appearance WHERE id={Merrick};");

            var m = new DescentMissionDataV1(db, 1561, "Merrick and his Mercenaries", 14181, Fortuna, Fortuna, 47);
            m.Prerequisite(1465);
            m.FlagPrerequisite(1464001, 1, "Delivered the package to Kath", 2);
            m.LevelPrerequisite(47, 3);
            m.Reward(130000, 9400, new uint[] { 36359, 21120, 39876, 28654 });
            m.Objective(2, 14186, 14187, 0, MissionObjectiveState.Incomplete);
            m.Objective(1, 14189, 14190, 1, MissionObjectiveState.Inactive, 14191);
            m.Transition(2);
            m.Conversation(2, 1457);
            m.Indicator(2, 2, 382, 387.6, 277, 5);
            m.Action(2, 1, MissionActionKind.RevealObjective, targetObjective: 1);
            m.Action(2, 2, MissionActionKind.ActivateObjective, targetObjective: 1, state: MissionObjectiveState.Incomplete);
            m.Scenario(21, "Merrick refuses", 0);
            m.Action(2, 3, MissionActionKind.StartScenario, scenario: 21);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.CreatureKilled, Opponent, 1, counter: 0);
            m.Indicator(1, 1, 382, 387.6, 277, 5);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1561",
                "14181-14185. Speak on Fortuna's behalf (14186) to package 1457, reply 14188. Eliminate Merrick (14189), counter 14191.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79",
                "Level 47 and prior delivery. Third teleporter reaches Merrick.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentMerrickV1",
                "ESTIMATE. Fortuna offers and pays after 1465 on Kath's path. Gate at 47. Personal copy at the contact, 14500 HP, 340 armor, Magma officer pistol. XP as 1539, credits and armor as 1471.", 0.3);

            // The public speaker must remain available to players on North's path.
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.Dialogue = new() { new(2, 1457, 1, transitionId: 1, sourceCreatureId: Merrick) };
            scene.Actors["merrick"] = new SceneActorDefinition("merrick", SceneActorKind.Creature, Opponent,
                new(382, 387.6f, 277), Orientation: 0, InitiallyInteractable: false,
                OwnerOnly: true, ReplacesPublicSpawnId: Merrick, ReplaceWhilePresent: true,
                GameplayPolicy: new ActorGameplayPolicy
                {
                    RewardScenarioKills = true, TrackParticipation = true,
                    Loot = new AuthoredLootProfile(System.Array.Empty<LootDrop>())
                });
            scene.Sequences[21] = new SceneSequenceDefinition
            {
                World =
                {
                    new EnsureActorIntent("refusal", "merrick"),
                    QuestSceneIntents.Attack("fight", "merrick")
                }
            };
            scene.DefeatSequences = new() { ["merrick"] = 22 };
            scene.Sequences[22] = new SceneSequenceDefinition
            {
                World = { new RemoveActorIntent("restore-speaker", "merrick") }
            };
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, 1561);
            db.Sql($"DELETE FROM creature_appearance WHERE id={Opponent};");
            db.Sql($"DELETE FROM creature_stat WHERE id={Opponent};");
            db.Sql($"DELETE FROM creature WHERE id={Opponent};");
        }
    }
}
