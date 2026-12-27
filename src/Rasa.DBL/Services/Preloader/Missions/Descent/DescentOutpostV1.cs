using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Structures.World;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentOutpostV1
    {
        private const uint Mission = 1528, Richardson = 820033, Kayle = 820036, Outpost = 2163;

        public static void Up(MigrationBuilder db)
        {
            db.Sql("INSERT INTO creature (id,comment,class_id,faction,level,max_hp,name_id,run_speed,walk_speed,action1,action2,action3,action4,action5,action6,action7,action8) " +
                "SELECT 820036,'Captain Marcus Kayle - Outpost Inferno',class_id,faction,level,max_hp,9712,run_speed,walk_speed,0,0,0,0,0,0,0,0 FROM creature WHERE id=510153;");
            db.Sql("INSERT INTO creature_appearance (id,slot_id,class_id,color) SELECT 820036,slot_id,class_id,color FROM creature_appearance WHERE id=510153;");
            db.Sql(Sql.Pool(Kayle, 188.1737, 32.69, 43.9795, Outpost, Kayle, 1, 1, 20, 0));
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820036,1791,'Captain Marcus Kayle');");

            var m = new DescentMissionDataV1(db, Mission, "Inferno at the Outpost", 13635, Richardson, Kayle, 45);
            m.Reward(75000, 4800, new (uint, uint)[0],
                new[] { (45068U, 2U), (118909U, 2U), (111050U, 4U), (111040U, 4U) });
            m.Objective(1, 13640, 13641, 0, MissionObjectiveState.Incomplete);
            m.Objective(2, 13642, 13643, 1, MissionObjectiveState.Inactive);
            // Show the exterior door, but credit the actual arrival in the squad's instance.
            m.MapArea(1, Outpost);
            m.Transition(1);
            m.EnterArea(1, 1);
            m.Indicator(1, 1, 26.9251, 444.5034, -317.1158, 6);
            m.Action(1, 1, MissionActionKind.RevealObjective, targetObjective: 2);
            m.Action(1, 2, MissionActionKind.ActivateObjective, targetObjective: 2, state: MissionObjectiveState.Incomplete);
            m.Transition(2);
            m.Conversation(2, 1791);
            m.Indicator(2, 2, 188.1737, 32.69, 43.9795, 6, Outpost);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1528",
                "13635-13643. Richardson 9668 sends player inside to Kayle 9712. Reply 13899, objective 2 package 1791 flag 1.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost",
                "Richardson to Kayle. 75000 XP, 4800 credits and four Class IX supplies. Tenacity follows.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20081202022828/http://tr.mmodb.com/quests/inferno-at-the-outpost-348.php",
                "Level 45. Locate Outpost Inferno and speak to Captain Marcus Kayle.", 0.5);
            m.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentOutpostV1",
                "ESTIMATE. Independent offer, entry on map arrival, Kayle position and North appearance, marker radii. Four fixed stacks of 2/2/4/4 as on Spoils of War.", 0.3);
            // The map area makes 2163 the default. Pin the exterior indicator to Descent.
            m.Enable(new MissionSceneDefinition { MapContextId = Outpost });
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            foreach (var table in new[] { "npc_package", "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id=820036;");
        }
    }
}
