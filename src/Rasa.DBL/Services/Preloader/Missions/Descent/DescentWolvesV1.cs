using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentWolvesV1
    {
        private const uint Karloff = 820022, Map = 2047;

        public static void Up(MigrationBuilder db)
        {
            DescentFortVirgilV1.Contact(db, Karloff, "Agent Karloff", 9693, 810010, 121, 258.2, 463);
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820022,1778,'Agent Karloff');");

            // Only 14036 gives Max's charm. Only 14118 passes on his weapon.
            Add(db, 1489, 13301, 14116, 1550, true);
            Add(db, 1490, 13306, 14127, 1488, false);
        }

        private static void Add(MigrationBuilder db, uint id, uint title, uint objective, uint seismic, bool weapon)
        {
            var m = new DescentMissionDataV1(db, id, "Operation Wolves Den", title, null, Karloff, 46);
            m.Prerequisite(seismic);
            m.FlagPrerequisite(1470001, weapon ? 1U : 2U, weapon ? "Returned the armor" : "Reported only the note", 2);
            m.RadioOffer(MissionOfferSourceDefinition.MissionRewarded(seismic, Map),
                new(MissionOfferSourceKind.ServerEvent, MissionOfferSourceDefinition.MapArrivalKey, Map),
                new(MissionOfferSourceKind.ServerEvent, "area.enter:1", Map));
            // Return to the entrance for a fresh call after declining or timing out.
            m.Area(1, Map, 177.5, 242.2, 37, 12, 6);
            m.Reward(130000, 9400, new uint[] { 46393, 46449, 46497, 46425 }, weapon ? new uint[] { 115851 } : null);
            m.Objective(1, objective, objective + 1, 0, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Conversation(1, 1778);
            m.Indicator(1, 1, 121, 258.2, 463, 5);
            m.FailOnDeadline(1, 600, transition: 2);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            m.Evidence(1, MissionEvidenceSourceKind.Client, $"native:missionconversation/{id}",
                $"Texts {title}-{title + 4}. Deliver data to Karloff 9693, objective {objective}, package 1778 flag 1, reply {objective + 2}. Only 14118 mentions Max's favorite weapon.");
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentWolvesV1",
                $"ESTIMATE. After {seismic}. Match the weapon reply to the charm route. Level 46, 130000 XP. Armor templates and 115851 rifle on 1489. Earhardt model, Y 258.2. Timer from acceptance. Reoffer on arrival and tunnel entry.", 0.3);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Operation_Wolves_Den",
                "Radio after Seismic Situation. Ten minutes. Karloff at 121,463. 9400 credits and four level 45 prototype armor options.", 0.5);
            m.Enable();
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, 1490);
            DescentMissionDataV1.Remove(db, 1489);
            foreach (var table in new[] { "npc_package", "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id=820022;");
        }
    }
}
