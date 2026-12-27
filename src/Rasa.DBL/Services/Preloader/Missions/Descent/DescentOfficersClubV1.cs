using System.Collections.Generic;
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
    public static class DescentOfficersClubV1
    {
        private const uint Map = 2047, Cannell = 820007, Sara = 820008, Bernstein = 820009, Murray = 820010;
        private static readonly uint[] Armor = { 33749, 24364, 39876, 19693 };

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Cannell, "Corporal Cannell", 9345, 510159, -327, 737.24, -619);
            Contact(db, Sara, "Sara Montefell", 9330, 510154, -282, 737.2, -655);
            Contact(db, Bernstein, "Base Guard Bernstein", 9430, 510157, -351.6, 737.8, -663.6);
            Contact(db, Murray, "Private Murray", 9442, 510159, -347.44, 714.60, -694.44);
            db.Sql("UPDATE creature SET run_speed=9, walk_speed=5 WHERE id=820008;");
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820007,1465,'Corporal Cannell')," +
                "(820008,1461,'Sara Montefell'),(820009,1545,'Base Guard Bernstein');");
            Daughter(db);
            Leap(db);
            Skeletons(db);
        }

        private static void Next(DescentMissionDataV1 m, uint from, uint to)
        {
            m.Action(from, 1, MissionActionKind.RevealObjective, targetObjective: to);
            m.Action(from, 2, MissionActionKind.ActivateObjective, targetObjective: to, state: MissionObjectiveState.Incomplete);
        }

        private static void Evidence(DescentMissionDataV1 m, uint id, string client, string estimate)
        {
            m.Evidence(1, MissionEvidenceSourceKind.Client, $"native:missionconversation/{id}", client);
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentOfficersClubV1",
                "ESTIMATE. Level 46, placement, NPC models and initiation prerequisites. " + estimate, 0.3);
        }

        private static void Daughter(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1351, "The General's Daughter", 11040, Cannell, Murray, 46);
            m.Reward(90000, 5100, Armor);
            m.Objective(5, 13412, 13413, 0, MissionObjectiveState.Incomplete);
            m.Objective(4, 11129, 11130, 1, MissionObjectiveState.Inactive);
            m.Objective(3, 11107, 11108, 2, MissionObjectiveState.Inactive);
            m.Objective(1, 11102, 11103, 3, MissionObjectiveState.Inactive);
            foreach (var step in new uint[] { 5, 4, 3, 1 })
                m.Transition(step);
            m.Conversation(5, 1461);
            m.Indicator(5, 5, -282, 737.2, -655);
            Next(m, 5, 4);
            m.ObjectiveState(4, 5, MissionObjectiveState.Completed);
            Next(m, 4, 3);

            // The guard is friendly. Only this assignment can be caught before distracting him.
            m.Conversation(3, 1545);
            m.Indicator(3, 3, -351.6, 737.8, -663.6);
            m.Area(2, Map, -366, 737, -664, 5);
            m.Transition(3, 2, 2, MissionObjectiveState.Failed);
            m.EnterArea(3, 2, 2);
            Next(m, 3, 1);
            m.Area(1, Map, -347.44, 714.6, -694.44, 6);
            m.EnterArea(1, 1);
            m.Indicator(1, 1, -347.44, 714.6, -694.44, 6);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            var scene = AbyssObjectivesV1.Sequence(Map);
            scene.HiddenObjectiveIds = new() { 4 };
            m.Scenario(21, "Sara follows", 0);
            m.Action(4, 3, MissionActionKind.StartScenario, scenario: 21);
            AbyssTampeiiV1.Escort(scene, "sara", Sara, Sara, new(-282, 737.2f, -655), 21, follows: true);
            m.Scenario(22, "Sara reaches Murray", 0);
            m.Action(1, 2, MissionActionKind.StartScenario, scenario: 22);
            AbyssTampeiiV1.Escort(scene, "sara-arrived", Sara, Sara, new(-346, 714.6f, -694), 22, "sara");
            Evidence(m, 1351, "11042 and 11043 send Sara to Murray. 13414 package 1461, hidden 11129, 11128 package 1545.",
                "Cannell to Murray. Personal escort. Undistracted hub crossing fails. 90000 XP, 5100 credits, armor as 1340.");
            m.Enable(scene);
        }

        private static void Leap(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1348, "Take a Flying Leap", 10992, Cannell, Cannell, 46);
            m.Prerequisite(1351);
            m.Reward(60000, 3450, Armor);
            var scene = AbyssObjectivesV1.Sequence(Map);
            scene.Supply(1348, "telechute", 97498);
            scene.HiddenObjectiveIds = new() { 6 };
            scene.ObjectiveCreditBonuses = new() { [7] = 3450 };
            scene.Dialogue = new();
            uint[] titles = { 11002, 11004, 11019, 11021, 11027, 11032, 11029 };
            for (uint id = 1; id <= titles.Length; id++)
            {
                m.Objective(id, titles[id - 1], titles[id - 1] + 1, id - 1,
                    id == 1 ? MissionObjectiveState.Incomplete : MissionObjectiveState.Inactive, required: id <= 2 || id == 6);
                m.Transition(id);
            }
            // The top of this volume is below the walking surface of the pad.
            m.Area(1, Map, -345, 720, -599, 10, 15);
            foreach (var leap in new uint[] { 1, 3, 5 })
            {
                m.EnterArea(leap, 1);
                m.Indicator(leap, leap, -345, 737, -602);
                Next(m, leap, leap == 5 ? 7 : leap + 1);
                var sequence = 20 + leap;
                m.Scenario(sequence, $"Telechute jump {leap / 2 + 1}", 0);
                m.Action(leap, 3, MissionActionKind.StartScenario, scenario: sequence);
                scene.Sequences[sequence] = new SceneSequenceDefinition
                {
                    World = { new TransferIntent($"telechute-{leap}", Map, new(-330, 737.5f, -619), 0) }
                };
            }
            foreach (var report in new uint[] { 2, 4 })
            {
                m.Transition(report, 2, 2);
                m.Conversation(report, 1465);
                m.Conversation(report, 1465, 1, 2);
                m.Indicator(report, report, -327, 737.24, -619);
                scene.Dialogue.Add(new MissionDialogueTopicDefinition(report, 1465, 1, MissionDialogueKind.Choice,
                    choices: new Dictionary<int, uint> { [1] = 1, [2] = 2 }));
                Next(m, report, report + 1);
                Finish(report, 2);
            }
            // Only a stop choice or the final report activates the required hidden outcome.
            m.ObjectiveState(6, 2, MissionObjectiveState.Completed);
            m.Transition(6, 2, 2);
            m.ObjectiveState(6, 2, 4, MissionObjectiveState.Completed);
            m.Transition(6, 3, 3);
            m.ObjectiveState(6, 3, 7, MissionObjectiveState.Completed);
            m.Conversation(7, 1465);
            m.Indicator(7, 7, -327, 737.24, -619);
            Finish(7, 1);

            void Finish(uint report, uint branch)
            {
                m.Action(report, 1, MissionActionKind.RevealObjective, targetObjective: 6, transition: branch);
                m.Action(report, 2, MissionActionKind.ActivateObjective, targetObjective: 6,
                    state: MissionObjectiveState.Incomplete, transition: branch);
                m.Action(report, 3, MissionActionKind.GrantReward, reward: 1, transition: branch);
            }
            Evidence(m, 1348, "10994 telechute. 11002, 11019, 11027 jumps. Package 1465 choices on 2 and 4, final bonus on 7.",
                "Pad fall volume and return. Early stop pays base. 60000 XP, 3450 credits, armor as 1340, extra 3450 for three.");
            m.Enable(scene);
        }

        private static void Skeletons(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1359, "The Skeletons in your Closet", 11178, Cannell, Cannell, 46);
            m.Prerequisite(1348);
            m.Reward(60000, 3450, Armor);
            Site(1, 11318, -335, 737.66, -618);
            Site(2, 11320, -315.5, 737.77, -669.5);
            Site(3, 11322, -235, 737.8, -615);
            Next(m, 1, 2);
            Next(m, 2, 3);
            m.Action(3, 1, MissionActionKind.GrantReward, reward: 1);
            Evidence(m, 1359, "11179, 11318, 11320, 11322 report at arrival, shop and hospital. 11181 promises armor.",
                "Ordered area entry starting at dropship. Cannell rewards 60000 XP, 3450 credits and armor as 1340.");
            m.Enable();

            void Site(uint id, uint title, double x, double y, double z)
            {
                m.Objective(id, title, title + 1, id - 1, id == 1 ? MissionObjectiveState.Incomplete : MissionObjectiveState.Inactive);
                m.Transition(id);
                m.Area(id, Map, x, y, z, 6);
                m.EnterArea(id, id);
                m.Indicator(id, id, x, y, z, 6);
            }
        }

        public static void Down(MigrationBuilder db)
        {
            foreach (var id in new uint[] { 1359, 1348, 1351 })
                DescentMissionDataV1.Remove(db, id);
            db.Sql("DELETE FROM npc_package WHERE id BETWEEN 820007 AND 820009;");
            foreach (var table in new[] { "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id BETWEEN 820007 AND 820010;");
        }
    }
}
