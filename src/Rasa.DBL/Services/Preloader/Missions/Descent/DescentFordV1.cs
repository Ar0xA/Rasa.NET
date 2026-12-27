using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentFordV1
    {
        private const uint Mission = 1770, Grotto = 1823;

        public static void Up(MigrationBuilder db)
        {
            // The seeded ledge is disconnected from the entrance. Keep the existing captain.
            db.Sql("UPDATE spawnpool SET pos_x=312,pos_y=203.808,pos_z=-183 WHERE id=510194 AND map_context_id=1823 AND creature_1_Id=510194;");
            var m = new DescentMissionDataV1(db, Mission, "Il Spiritu Sanctus Grotto", 17653, 820013, 510194, 50);
            m.Reward(150000, 7500, new (uint, uint)[0],
                new (uint, uint)[] { (111235, 1), (45070, 3), (111021, 3), (111031, 3) });
            m.Objective(1, 17744, 17745, 0, MissionObjectiveState.Incomplete);
            m.Objective(2, 17746, 17747, 1, MissionObjectiveState.Inactive);
            m.MapArea(1, Grotto);
            m.Transition(1);
            m.EnterArea(1, 1);
            m.Indicator(1, 1, -570.35, 629.95, 718.4, 4);
            m.Action(1, 1, MissionActionKind.RevealObjective, targetObjective: 2);
            m.Action(1, 2, MissionActionKind.ActivateObjective, targetObjective: 2, state: MissionObjectiveState.Incomplete);

            // The captain's debrief is the turn-in. No separate objective conversation exists.
            m.Area(2, Grotto, 312, 203.808, -183, 5, 3);
            m.Transition(2);
            m.EnterArea(2, 2);
            m.Indicator(2, 1, 312, 203.808, -183, 5, Grotto);
            m.FailOnDeadline(2, 600, transition: 2);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1770",
                "17653-17657 and 17744-17747. Enter the Grotto then find Bowers. Names 9542 and 10178. Classes 26545, 22553, 26271 and 26281.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Il_Spiritu_Sanctus_Grotto",
                "Level 50, Ford at Fortuna to Captain Danny Bowers, ten minutes, 7500 credits, Class X EMP bomb and three each of med packs, concussion and EMP grenades.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentFordV1",
                "ESTIMATE. Independent offer. Start the clock on instance entry. Bowers on the connected approach, find within five metres then debrief as in 1503. Same XP as 1503, fixed supplies, EMP bomb 111235.", 0.3);
            var scene = Abyss.AbyssObjectivesV1.Sequence(Grotto);
            scene.BoundMapContextId = Grotto;
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("UPDATE spawnpool SET pos_x=286.79998779296875,pos_y=231.8,pos_z=-144.89999389648438 WHERE id=510194 AND map_context_id=1823 AND creature_1_Id=510194;");
        }
    }
}
