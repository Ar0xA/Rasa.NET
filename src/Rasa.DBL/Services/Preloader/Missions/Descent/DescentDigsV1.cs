using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentDigsV1
    {
        private const uint Map = 2047, Montefell = 820001, Daro = 820011, Albert = 820012,
            Ford = 820013, Worker = 820014, LightBender = 820015;
        private static readonly uint[] Armor = { 33749, 24364, 39876, 19693 };

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Daro, "Curator Daro", 9545, 510159, -504.53, 595.3, 431.73);
            Contact(db, Albert, "Albert Corman", 9688, 510157, -506.8, 595, 433.2);
            Contact(db, Ford, "Archeologist Ford", 9542, 510154, -815.07, 641.87, 435.33);
            Contact(db, Worker, "Corman Archeologists", 9689, 510154, -506.53, 595.4, 429.2);
            db.Sql("UPDATE creature SET run_speed=9, walk_speed=5 WHERE id=820014;");
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820011,1656,'Curator Daro'),(820012,1772,'Albert Corman');");
            db.Sql(Sql.Creature(LightBender, "Light Bender - Descent", 7120, 46, 10406, 0, 30, 54012));
            db.Sql(Sql.Stat(LightBender, 10406, 340));
            db.Sql(Sql.Pool(LightBender, -462.53, 601.07, 322.27, Map, LightBender, 3, 3, 300, 4));
            Thieves(db);
            Artifacts(db);
            Defender(db);
        }

        private static void Evidence(DescentMissionDataV1 m, uint id, string client, string estimate)
        {
            m.Evidence(1, MissionEvidenceSourceKind.Client, $"native:missionconversation/{id}", client);
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentDigsV1",
                "ESTIMATE. Independent, level 46, 1340 armor, NPC models and positions. " + estimate, 0.3);
        }

        private static void Thieves(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1405, "Thieves in the Night", 12086, Daro, Daro, 46);
            m.Reward(130000, 6900, Armor);
            m.Objective(1, 12251, 12252, 0, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.ItemAcquired, 25791, 10);
            m.Indicator(1, 1, -462.53, 601.07, 322.27, 12);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            Evidence(m, 1405, "12087 and 12088 ten artifacts stolen by Light Benders at the peripheral site. MisDescentItemThievesArtifact 25791.",
                "Daro. Guaranteed personal pickup from three Light Benders using Marshes 760331 attacks. 130000 XP, 6900 credits.");
            m.Enable(new MissionSceneDefinition
            {
                ExistingFactObjectiveIds = new() { 1 },
                Items = new()
                {
                    new MissionItemBinding("stolen", 110826, MissionItemScope.CharacterOwned, 10,
                        MissionItemCleanupDisposition.Retain, MissionItemCleanupDisposition.Retain, MissionItemCleanupDisposition.Retain,
                        TurnInQuantity: 10, Drop: new MissionItemDropDefinition(new uint[] { LightBender }, 1, Map, 100, 1))
                }
            });
        }

        private static void Artifacts(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1406, "Just the Artifacts, Man", 12091, Montefell, Montefell, 46);
            m.Reward(60000, 3450, Armor);
            m.Objective(1, 13215, 13216, 0, MissionObjectiveState.Incomplete);
            m.Objective(2, 13218, 13219, 1, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Conversation(1, 1656);
            m.Indicator(1, 1, -504.53, 595.3, 431.73, 6);
            m.Action(1, 1, MissionActionKind.IssueMissionItem,
                itemIntent: new IssueMissionItemIntent("phi-artifact", 1406, "phi", 111140, 1));
            m.Transition(2);
            m.ObjectiveState(2, 1, MissionObjectiveState.Completed);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);
            Evidence(m, 1406, "12092 and 12093 return Daro's find to Montefell. 13217 package 1656. MisDescentItemMontefellsArtifact 26387.",
                "One exchange, second objective follows on receipt. No named prerequisite in 13217. 60000 XP, 3450 credits.");
            m.Enable(new MissionSceneDefinition
            {
                Items = new()
                {
                    new MissionItemBinding("phi", 111140, MissionItemScope.AssignmentIssued, 1,
                        MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove,
                        TurnInQuantity: 1)
                }
            });
        }

        private static void Defender(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1462, "Defender of the Weak", 13023, Ford, Ford, 46);
            m.Reward(90000, 5100, Armor);
            m.Objective(1, 13208, 13209, 0, MissionObjectiveState.Incomplete);
            m.Objective(2, 13211, 13212, 1, MissionObjectiveState.Inactive);
            m.Transition(1);
            m.Conversation(1, 1772);
            m.Indicator(1, 1, -506.8, 595, 433.2, 6);
            m.Action(1, 1, MissionActionKind.RevealObjective, targetObjective: 2);
            m.Action(1, 2, MissionActionKind.ActivateObjective, targetObjective: 2, state: MissionObjectiveState.Incomplete);
            m.Scenario(21, "Archeologist follows", 0);
            m.Action(1, 3, MissionActionKind.StartScenario, scenario: 21);
            m.Transition(2);
            m.Area(2, Map, -815.07, 641.87, 435.33, 7);
            m.EnterArea(2, 2);
            m.Indicator(2, 2, -815.07, 641.87, 435.33, 7);
            m.Scenario(22, "Archeologist reaches Fortuna", 0);
            m.Action(2, 1, MissionActionKind.StartScenario, scenario: 22);
            m.Action(2, 2, MissionActionKind.GrantReward, reward: 1);
            var scene = AbyssObjectivesV1.Sequence(Map);
            AbyssTampeiiV1.Escort(scene, "worker", Worker, Worker, new(-506.53f, 595.4f, 429.2f), 21, follows: true);
            AbyssTampeiiV1.Escort(scene, "worker-arrived", Worker, Worker, new(-813, 641.87f, 436), 22, "worker");
            Evidence(m, 1462, "13024 and 13211 escort one archeologist to Fortuna Village. 13210 Albert Corman, package 1772, describes a woman.",
                "Ford gives and receives. Personal invulnerable follower 9689. Owner enters village to finish. 90000 XP, 5100 credits.");
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            foreach (var id in new uint[] { 1462, 1406, 1405 })
                DescentMissionDataV1.Remove(db, id);
            db.Sql("DELETE FROM npc_package WHERE id IN (820011,820012);");
            foreach (var table in new[] { "spawnpool", "creature_stat", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id BETWEEN 820011 AND 820015;");
        }
    }
}
