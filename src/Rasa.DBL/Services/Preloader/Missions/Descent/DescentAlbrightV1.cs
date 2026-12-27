using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentAlbrightV1
    {
        private const uint Interception = 1503, Betrayal = 1504, Outpost = 2163;
        private const uint Rogers = 820040, Albright = 820041, Dockery = 820037, Letter = 111175;

        public static void Up(MigrationBuilder db)
        {
            // The delivery can be taken without Tenacity. Keep the west approach to
            // Dockery clear by placing the assault on the far side of the artifact.
            Assault(db, 820038, 1, "pos_x=536, pos_y=-5.91, pos_z=-93", 0);
            Assault(db, 820039, 3, "pos_x=546, pos_y=-5.91, pos_z=-101", 0);
            Contact(db, Rogers, "Lieutenant Rogers", 9707, 510153, 201, 24.69, -7);
            Contact(db, Albright, "Scientist Luther Albright", 9710, 820016, 331, 32.69, -257);
            db.Sql("UPDATE spawnpool SET map_context_id=2163 WHERE id IN (820040,820041);");
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820037,1790,'Major Dockery');");

            var find = new DescentMissionDataV1(db, Interception, "Interception", 13423, Rogers, Albright, 45);
            find.Prerequisite(1528);
            find.Reward(150000, 7200, new uint[] { 18288, 12075, 11937, 12123 });
            find.Objective(1, 13428, 13429, 0, MissionObjectiveState.Incomplete);
            find.Area(1, Outpost, 331, 32.69, -257, 5);
            find.Transition(1);
            find.EnterArea(1, 1);
            find.Indicator(1, 1, 331, 32.69, -257, 5, Outpost);
            find.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            find.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1503",
                "13423-13429. Find Albright in Outpost Inferno. No objective conversation. Names 9707 Rogers, 9710 Scientist Luther Albright.");
            find.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Interception_%28Descent%29",
                "Rogers to Albright after 1528. 150000 XP, 7200 credits, repair tool cannon, pulse disperser, rifle, laser torqueshell rifle.", 0.5);
            find.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/",
                "Level 45 in the Descent list.", 0.5);
            find.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentAlbrightV1",
                "ESTIMATE. North and Yardley appearances. Rogers by the entrance bend, Albright in the workstation room, 5 m discovery. Choose one uncommon level 45 variant, direct repair tool as on Hyper Links.", 0.3);
            find.Enable(new MissionSceneDefinition { MapContextId = Outpost });

            var deliver = new DescentMissionDataV1(db, Betrayal, "Betrayal", 13430, Albright, Dockery, 45);
            deliver.Prerequisite(Interception);
            deliver.Reward(75000, 4800, new (uint, uint)[0],
                new[] { (111234U, 3U), (118816U, 3U), (111020U, 6U), (45448U, 6U) });
            deliver.Objective(1, 13827, 13828, 0, MissionObjectiveState.Incomplete);
            deliver.Transition(1);
            deliver.Conversation(1, 1790);
            deliver.Indicator(1, 1, 507, -5.91, -112.73, 5, Outpost);
            deliver.Action(1, 1, MissionActionKind.ConsumeMissionItem,
                itemIntent: new ConsumeMissionItemIntent("dockery-takes-letter", Betrayal, "letter", 1, MissionItemScope.AssignmentIssued));
            deliver.Action(1, 2, MissionActionKind.GrantReward, reward: 1);
            deliver.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1504",
                "13430-13434, 13827-13829. Albright to Dockery 9711, package 1790 flag 1. Albright's Letter class 26427, Mis_OutpostInferno_Letter.");
            deliver.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Betrayal",
                "After Interception (Descent). 75000 XP, 4800 credits. Class IX EMP bombs and adrenaline boosters x3, concussion and fragmentation grenades x6.", 0.5);
            deliver.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20081010175404/http://tr.mmodb.com/quests/betrayal-350.php",
                "Level 45.", 0.5);
            deliver.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentAlbrightV1",
                "ESTIMATE. Issue one letter on acceptance, consume in dialogue. Marker radius 5 m. Give all four stacks, EMP bomb 111234 as in Indra Caverns. " +
                "Move Tenacity soldiers and Sarbuk to the northeast side, use point-pool group spacing, leaving the western delivery approach clear.", 0.3);
            deliver.Enable(new MissionSceneDefinition
            {
                Script = "data.sequence",
                MapContextId = Outpost,
                Items = new()
                {
                    new MissionItemBinding("letter", Letter, MissionItemScope.AssignmentIssued, 1,
                        MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove)
                },
                AcceptanceItems = new() { new IssueMissionItemIntent("albright-gives-letter", Betrayal, "letter", Letter, 1) }
            });
        }

        private static void Assault(MigrationBuilder db, uint pool, uint objective, string position, uint radius)
        {
            db.Sql($"UPDATE spawnpool SET {position}, radius={radius} WHERE id={pool} AND map_context_id=2163;");
            db.Sql($"UPDATE mission_indicator SET {position} WHERE mission_id=1505 AND content_revision='descent_1_16_5' AND objective_id={objective};");
        }

        public static void Down(MigrationBuilder db)
        {
            Assault(db, 820038, 1, "pos_x=525.73, pos_y=-5.91, pos_z=-126.4", 3);
            Assault(db, 820039, 3, "pos_x=538.27, pos_y=-5.91, pos_z=-104.4", 0);
            DescentMissionDataV1.Remove(db, Betrayal);
            DescentMissionDataV1.Remove(db, Interception);
            db.Sql("DELETE FROM npc_package WHERE id=820037 AND package_id=1790;");
            foreach (var table in new[] { "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id IN (820040,820041);");
        }
    }
}
