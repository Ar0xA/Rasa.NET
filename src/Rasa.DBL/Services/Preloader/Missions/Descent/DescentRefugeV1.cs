using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentRefugeV1
    {
        private const uint Hatch = 820043, Refuge = 2156;

        public static void Up(MigrationBuilder db)
        {
            // Centre the trigger below the west lip. The client marker itself is on solid ground.
            db.Sql("INSERT INTO map_link (id,map_context_id,pos_x,pos_y,pos_z,radius,dest_map_context_id,dest_pos_x,dest_pos_y,dest_pos_z,dest_rotation,kind,enabled,comment) VALUES " +
                "(820101,2047,241,130,225,9,2156,-181,0.555,128,-0.46,1,1,'Descent pit to the Refuge')," +
                "(820102,2156,-181,0.555,128,4,2047,254,146.36,220,1.57,1,1,'Refuge to Descent rim');");
            Contact(db, Hatch, "Lt. Hatch", 9747, 510153, -185, 1.555, 136);
            db.Sql("UPDATE spawnpool SET map_context_id=2156 WHERE id=820043;");
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820043,1938,'Lt. Hatch');");
            Add(db, 1553, 14091, 14269, 510155, 1471, 2);
            Add(db, 1558, 14133, 14272, 510156, 1465, 1);
        }

        private static void Add(MigrationBuilder db, uint mission, uint title, uint objective, uint giver, uint prior, uint path)
        {
            var m = new DescentMissionDataV1(db, mission, "Into the Refuge", title, giver, Hatch, 45);
            m.Prerequisite(prior);
            m.FlagPrerequisite(1464001, path, "Special Deliveries route", 2);
            m.Reward(75000, 4700, new (uint, uint)[0],
                new (uint, uint)[] { (111234, 2), (118900, 2), (111050, 4), (111040, 4) });
            m.Objective(1, objective, objective + 1, 0, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Conversation(1, 1938);
            m.Indicator(1, 1, 251.49, 146.29, 224.75, 6);
            m.Indicator(1, 2, -185, 1.555, 136, 5, Refuge);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            m.Evidence(1, MissionEvidenceSourceKind.Client, $"native:missionconversation/{mission}",
                $"Texts {title}-{title + 4}, {objective}-{objective + 2}. Four points, jump into the Refuge, package 1938. Hatch name 9747.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Into_the_Refuge",
                "Fortuna Smiles, both contacts in briefing, Hatch, 4700 credits and four Class IX consumables.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php",
                "Merrick to Hatch, level 45 and reward 4700. Neither source identifies the server mission ID.", 0.5);
            m.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentRefugeV1",
                "ESTIMATE. 1558 after 1465, 1553 after 1471, delivery flag, simultaneous points 35-38 on entry. Pit and return links, radii, Hatch position and North appearance. XP and fixed stack sizes as 1528.", 0.3);
            m.Enable(new MissionSceneDefinition { MapContextId = DescentMissionDataV1.MapContextId });
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, 1558);
            DescentMissionDataV1.Remove(db, 1553);
            foreach (var table in new[] { "npc_package", "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id={Hatch};");
            db.Sql("DELETE FROM map_link WHERE id IN (820101,820102);");
        }
    }
}
