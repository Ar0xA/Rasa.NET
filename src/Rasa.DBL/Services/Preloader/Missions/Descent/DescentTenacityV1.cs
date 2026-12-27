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
    public static class DescentTenacityV1
    {
        private const uint Mission = 1505, Kayle = 820036, Dockery = 820037, Raiders = 820038, Sarbuk = 820039, Outpost = 2163;

        public static void Up(MigrationBuilder db)
        {
            db.Sql("INSERT INTO creature (id,comment,class_id,faction,level,max_hp,name_id,run_speed,walk_speed,action1,action2,action3,action4,action5,action6,action7,action8) " +
                "SELECT 820037,'Major Dockery - Outpost Inferno',class_id,faction,level,max_hp,9711,run_speed,walk_speed,0,0,0,0,0,0,0,0 FROM creature WHERE id=510159;");
            db.Sql("INSERT INTO creature_appearance (id,slot_id,class_id,color) SELECT 820037,slot_id,class_id,color FROM creature_appearance WHERE id=510159;");
            db.Sql(Sql.Pool(Dockery, 507, -5.91, -112.73, Outpost, Dockery, 1, 1, 20, 0));
            db.Sql(Sql.Pool(Raiders, 525.73, -5.91, -126.4, Outpost, 531029, 3, 3, 500, 3));
            db.Sql("INSERT INTO creature (id,comment,class_id,faction,level,max_hp,name_id,run_speed,walk_speed,action1,action2,action3,action4,action5,action6,action7,action8) " +
                "SELECT 820039,'Hunter Lord Sarbuk - Outpost Inferno',class_id,faction,46,13494,9723,run_speed,walk_speed,action1,action2,action3,action4,action5,action6,action7,action8 FROM creature WHERE id=531028;");
            db.Sql(Sql.Stat(Sarbuk, 13494, 340));
            db.Sql(Sql.Pool(Sarbuk, 538.27, -5.91, -104.4, Outpost, Sarbuk, 1, 1, 500, 0));

            var m = new DescentMissionDataV1(db, Mission, "Tenacity", 13435, Kayle, Dockery, 45);
            m.Prerequisite(1528);
            m.Reward(150000, 7200, new uint[] { 12087, 11967, 12033, 12147 });
            m.Objective(1, 13440, 13441, 0, MissionObjectiveState.Incomplete);
            m.Objective(2, 13615, 13616, 1, MissionObjectiveState.Inactive);
            m.Objective(3, 13633, 13634, 2, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.SpawnPoolCleared, Raiders, null);
            m.Indicator(1, 1, 525.73, -5.91, -126.4, 8, Outpost);
            m.Action(1, 1, MissionActionKind.RevealObjective, targetObjective: 2);
            m.Action(1, 2, MissionActionKind.ActivateObjective, targetObjective: 2, state: MissionObjectiveState.Incomplete);
            m.Area(2, Outpost, 507, -5.91, -112.73, 5);
            m.Transition(2);
            m.EnterArea(2, 2);
            m.Indicator(2, 2, 507, -5.91, -112.73, 5, Outpost);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);

            // The squad can pull Sarbuk first. His single-creature pool also credits non-killers in this copy.
            m.Transition(3);
            m.Progress(3, MissionProgressEventKind.SpawnPoolCleared, Sarbuk, null);
            m.Indicator(3, 3, 538.27, -5.91, -104.4, 8, Outpost);
            m.Action(3, 1, MissionActionKind.GrantReward, reward: 1);
            var scene = AbyssObjectivesV1.Sequence(Outpost);
            scene.ExistingFactObjectiveIds = new() { 1, 3 };
            scene.Actors["sarbuk"] = new SceneActorDefinition("sarbuk", SceneActorKind.PublicSpawn, Sarbuk);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1505",
                "13435-13441,13615-13616,13633-13634. Kayle 9712, Dockery 9711, Sarbuk 9723. Holdout near the Eloh artifact.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Tenacity",
                "After 1528. Kayle, 150000 XP, 7200 credits and choice of laser cannon, incendiary shotgun, pulse chaingun or cryogenic injector gun.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentTenacityV1",
                "ESTIMATE. Level 45 uncommon variants, lower chamber positions and radii, Chen appearance, three Thrax, Hunter stats, squad clears in either order, proximity report after recapture and Dockery payout.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("DELETE FROM spawnpool WHERE id IN (820037,820038,820039);");
            db.Sql("DELETE FROM creature_stat WHERE id=820039;");
            db.Sql("DELETE FROM creature_appearance WHERE id=820037;");
            db.Sql("DELETE FROM creature WHERE id IN (820037,820039);");
        }
    }
}
