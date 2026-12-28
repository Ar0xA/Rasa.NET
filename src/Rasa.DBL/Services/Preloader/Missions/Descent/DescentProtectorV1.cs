using Microsoft.EntityFrameworkCore.Migrations;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Client 17728 requires the Protector and his soldiers. One squad pool
    // distinguishes these guards from the same holograms on the bridge.
    // ESTIMATE 0.3 for the composition, tuning, placement and nominal refill.
    public static class DescentProtectorV1
    {
        public static void Up(MigrationBuilder db)
        {
            db.Sql(Sql.Action(820054, "Sanctus Protector Forean lightning", 203, 1, 1, 40, 2500, 0, 476, 1428, 13));
            db.Sql(Sql.Creature(820054, "Forean Temple Protector - Sanctus Grotto", 25605, 50, 34650, 10179, 820054));
            db.Sql(Sql.Stat(820054, 34650, 1360));
            db.Sql(Sql.PoolSeconds(820054, 244, 170.93, -284, 1823, 820054, 1, 1, 120, 4));
            db.Sql("UPDATE spawnpool SET creature_2_Id=820053,creature_2_min_count=2,creature_2_max_count=2 WHERE id=820054;");
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql("DELETE FROM spawnpool WHERE id=820054;");
            db.Sql("DELETE FROM creature_stat WHERE id=820054;");
            db.Sql("DELETE FROM creature WHERE id=820054;");
            db.Sql("DELETE FROM creature_action WHERE id=820054;");
        }
    }
}
