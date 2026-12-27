using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentSidesV1
    {
        private const uint Mission = 1554, Ezekiel = 820044, Maw = 2051;

        public static void Up(MigrationBuilder db)
        {
            db.Sql("UPDATE spawnpool SET pos_x=-1124.4,pos_y=236.92,pos_z=-671.4 WHERE id=510144 AND map_context_id=2051;");
            db.Sql("UPDATE creature SET comment='Field Commander Welling - Gangus Forward Base' WHERE id=510144;");
            var m = new DescentMissionDataV1(db, Mission, "Choosing Sides", 14096, Ezekiel, null, 45);
            m.Prerequisite(1552);
            m.RadioCompletion();
            m.Reward(75000, 4800, new (uint, uint)[0],
                new (uint, uint)[] { (45448, 3), (111234, 1), (111050, 3), (45067, 3) });
            var scene = AbyssObjectivesV1.Sequence(2156);
            scene.Supply(Mission, "genes", 117042);
            scene.HiddenObjectiveIds = new() { 3 };
            m.Objective(1, 14275, 14276, 0, MissionObjectiveState.Incomplete, required: false);
            m.Objective(2, 14277, 14278, 1, MissionObjectiveState.Incomplete, required: false);
            m.Objective(3, 14279, 14280, 2, MissionObjectiveState.Incomplete);
            m.Indicator(1, 1, -577.1, 200.82, -1009.3, 5, Maw);
            m.Indicator(2, 2, -1124.4, 236.92, -671.4, 5, Maw);
            Officer(1, 1487);
            Officer(2, 1792);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1554",
                "14096-14100 and 14275-14282. Sherk 1487 or Welling 1792, reply 1. Hidden talk objective 3.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Choosing_Sides",
                "Ezekiel after Race to the Finish. Either officer in Howling Maw. 75000 XP, 4800 credits and four Class IX supplies.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentSidesV1",
                "ESTIMATE. 5 m markers. Issue one Logos Receptive DNA as gene data. Record recipient in 1554001, close the other topic and pay all four stacks by radio as one reward. One EMP bomb.", 0.3);
            m.Evidence(4, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Field_Commander_Welling",
                "Gangus Forward Base bunker (-1124.4, 236.9, -671.4). Standing height 236.92 on client floor.", 0.5);
            m.Evidence(5, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20081121021709/http://tr.mmodb.com/quests/choosing-sides-354.php",
                "Level 45, reward 4800.", 0.5);
            m.Enable(scene);

            void Officer(uint step, uint package)
            {
                m.Transition(step);
                m.Conversation(step, package);
                m.Action(step, 1, MissionActionKind.ConsumeMissionItem,
                    itemIntent: new ConsumeMissionItemIntent($"deliver-{step}", Mission, "genes", 1, MissionItemScope.AssignmentIssued));
                m.Action(step, 2, MissionActionKind.SetPlayerFlag, playerFlag: 1554001, playerFlagValue: step);

                // Either conversation satisfies the single hidden objective and closes the other topic.
                m.Transition(3, step, step);
                m.ObjectiveState(3, step, step, MissionObjectiveState.Completed);
                m.Action(3, 1, MissionActionKind.GrantReward, reward: 1, transition: step);
                m.Transition(step, 2, 2);
                m.ObjectiveState(step, 2, 3, MissionObjectiveState.Completed);
            }
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("UPDATE creature SET comment='Field Commander Welling - Dia Moroyo' WHERE id=510144;");
            db.Sql("UPDATE spawnpool SET pos_x=-1048.800048828125,pos_y=214.8800048828125,pos_z=-622.0999755859375 WHERE id=510144 AND map_context_id=2051;");
        }
    }
}
