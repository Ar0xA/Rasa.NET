using Microsoft.EntityFrameworkCore.Migrations;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Baneful Excavations, client 17661 and 17716. ESTIMATE 0.3 for the two groups,
    // placement, level 50 stats (810058), weapons and two-minute refill.
    public static class DescentStalkersV1
    {
        public static void Up(MigrationBuilder db)
        {
            db.Sql(Sql.Creature(820048, "Stalker - Sanctus Grotto", 3781, 50, 13200, 0, 78011));
            db.Sql(Sql.Creature(820049, "Strider - Sanctus Grotto", 9804, 50, 13200, 9099, 750032, 750033));
            db.Sql(Sql.Creature(820050, "Predator - Sanctus Grotto", 3902, 50, 13200, 0, 64009));
            foreach (var id in new uint[] { 820048, 820049, 820050 })
                db.Sql(Sql.Stat(id, 13200, 560));

            db.Sql(Sql.PoolSeconds(820048, 178.2, 160.68, -12.6, 1823, 820048, 1, 1, 120, 4));
            db.Sql(Sql.PoolSeconds(820049, 140.33, 163.44, -75.53, 1823, 820048, 1, 1, 120, 4));
            db.Sql("UPDATE spawnpool SET mode=2,creature_2_Id=id+1,creature_2_min_count=1,creature_2_max_count=1 WHERE id IN (820048,820049);");
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql("DELETE FROM spawnpool WHERE id IN (820048,820049);");
            db.Sql("DELETE FROM creature_stat WHERE id BETWEEN 820048 AND 820050;");
            db.Sql("DELETE FROM creature WHERE id BETWEEN 820048 AND 820050;");
        }
    }
}
