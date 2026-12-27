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
    public static class DescentGuardV1
    {
        private const uint Mission = 1563, Crowley = 510158, Guard = 820029;

        public static void Up(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, Mission, "Destroying Dystopia", 14261, Crowley, Crowley, 46);
            m.Reward(280000, 9400, new uint[] { 36359, 21120, 39876, 28654 });
            m.Objective(1, 14266, 14267, 0, MissionObjectiveState.Incomplete, 14268);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.CreatureKilled, Guard, 15, counter: 0);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            // Armored Kael, with the same four action types as the Centurion and Plateau Kael.
            db.Sql("INSERT INTO creature (id, comment, class_id, faction, level, max_hp, name_id, run_speed, walk_speed, " +
                "action1, action2, action3, action4, action5, action6, action7, action8) VALUES " +
                "(820029,'Mal Dys Elite Guard - Descent',3901,0,46,10406,9753,9,5,53135,53136,54011,58003,0,0,0,0);");
            db.Sql(Sql.Stat(Guard, 10406, 340));
            var scene = AbyssObjectivesV1.Sequence(2047);
            void Patrol(uint index, double x, double y, double z, double endX, double endY, double endZ)
            {
                var pool = Guard + index - 1;
                db.Sql(Sql.Pool(pool, x, y, z, 2047, Guard, 1, 1, 300, 0));
                db.Sql("INSERT INTO spawnpool_patrol (pool_id, step, pos_x, pos_y, pos_z, facing, pause_ms) VALUES " +
                    $"({pool},0,{Sql.F(x)},{Sql.F(y)},{Sql.F(z)},NULL,2000)," +
                    $"({pool},1,{Sql.F(endX)},{Sql.F(endY)},{Sql.F(endZ)},NULL,2000);");
                var role = $"elite-guard-{index}";
                scene.Actors[role] = new SceneActorDefinition(role, SceneActorKind.PublicSpawn, pool);
                m.Indicator(1, index, x, y, z, 12);
            }
            Patrol(1, 585, 482.82, 413.8, 585, 481.07, 404.8);
            Patrol(2, 647.8, 487.39, 460.3, 643.3, 487.12, 468.09);
            Patrol(3, 578.27, 495.37, 514.13, 578.27, 495.37, 505.13);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1563",
                "14261-14265. Eliminate 15 Mal Dys Elite Kael Guard and report to Specialist Crowley. Objective 14266-14268. Names 9753 and 9691.");
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentGuardV1",
                "ESTIMATE. Independent Crowley offer. Armored Kael 3901 with Plateau actions. Three public patrols and 30s respawn. Level, stats and payout as on Mal Dys 1471.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("DELETE FROM spawnpool_patrol WHERE pool_id BETWEEN 820029 AND 820031;");
            db.Sql("DELETE FROM spawnpool WHERE id BETWEEN 820029 AND 820031;");
            db.Sql("DELETE FROM creature_stat WHERE id=820029;");
            db.Sql("DELETE FROM creature WHERE id=820029;");
        }
    }
}
