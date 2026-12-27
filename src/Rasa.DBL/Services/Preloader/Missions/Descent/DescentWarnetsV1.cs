using Microsoft.EntityFrameworkCore.Migrations;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Nothing But Nests, client names 10167 and 10166. ESTIMATE 0.3 for combat values,
    // placement, two soldiers per hive, two spare hives and the queen's refill.
    public static class DescentWarnetsV1
    {
        public static void Up(MigrationBuilder db)
        {
            db.Sql(Sql.Action(820052, "Sanctus Warnet Queen call", 210, 1, 1, 40, 4000, 1200, 476, 1428, 13));
            db.Sql(Sql.Creature(820051, "Sanctus Warnet Soldier", 6262, 50, 13200, 10167, 53055));
            db.Sql(Sql.Creature(820052, "Sanctus Warnet Queen", 6263, 50, 34650, 10166, 820052, 53055));
            db.Sql(Sql.Stat(820051, 13200, 560));
            db.Sql(Sql.Stat(820052, 34650, 1360));
            db.Sql(Sql.PoolSeconds(820052, -78, 113.60, -189, 1823, 820052, 1, 1, 120, 0));

            db.Sql("INSERT INTO world_destructible (id,map_context_id,class_id,pos_x,pos_y,pos_z,rotation,hit_points,creature_id,creature_count,side,comment) VALUES " +
                "(820051,1823,21805,61.3470,150.5777,-73.9207,0,0,820051,2,0,'Sanctus Grotto hanging hive 1')," +
                "(820052,1823,21805,43.7243,146.0741,-35.5677,0,0,820051,2,0,'Sanctus Grotto hanging hive 2')," +
                "(820053,1823,21805,11.1370,146.4321,-3.6359,0,0,820051,2,0,'Sanctus Grotto hanging hive 3')," +
                "(820054,1823,21805,-7.2970,145.2902,1.1677,0,0,820051,2,0,'Sanctus Grotto hanging hive 4')," +
                "(820055,1823,21805,-27.8768,145.8906,-11.1802,0,0,820051,2,0,'Sanctus Grotto hanging hive 5')," +
                "(820056,1823,21805,-37.7888,147.1004,-35.9293,0,0,820051,2,0,'Sanctus Grotto hanging hive 6')," +
                "(820057,1823,21805,-17.9445,153.1909,-41.4123,0,0,820051,2,0,'Sanctus Grotto hanging hive 7')," +
                "(820058,1823,21805,5.2264,150.5160,-116.2716,0,0,820051,2,0,'Sanctus Grotto hanging hive 8')," +
                "(820059,1823,21805,8.5178,152.5586,-137.5286,0,0,820051,2,0,'Sanctus Grotto hanging hive 9')," +
                "(820060,1823,21805,12.0152,145.0751,-170.8556,0,0,820051,2,0,'Sanctus Grotto hanging hive 10')," +
                "(820061,1823,21805,-9.6727,138.0859,-179.3948,0,0,820051,2,0,'Sanctus Grotto hanging hive 11')," +
                "(820062,1823,21805,-32.5719,136.3491,-189.7860,0,0,820051,2,0,'Sanctus Grotto hanging hive 12');");
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql("DELETE FROM world_destructible WHERE id BETWEEN 820051 AND 820062 AND map_context_id=1823 AND class_id=21805;");
            db.Sql("DELETE FROM spawnpool WHERE id=820052;");
            db.Sql("DELETE FROM creature_stat WHERE id IN (820051,820052);");
            db.Sql("DELETE FROM creature WHERE id IN (820051,820052);");
            db.Sql("DELETE FROM creature_action WHERE id=820052;");
        }
    }
}
