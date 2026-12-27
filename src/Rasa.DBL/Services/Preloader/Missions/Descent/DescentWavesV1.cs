using Microsoft.EntityFrameworkCore.Migrations;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Holding Point. Scripted pools stay dormant until a runner needs the tunnels in this copy.
    public static class DescentWavesV1
    {
        public static void Up(MigrationBuilder db)
        {
            // ESTIMATE 0.3. One level 46 Thrax at each junction, with the 30 s Descent refill.
            db.Sql(Sql.Pool(820046, -269, 12, -112, 2156, 820018, 1, 1, 300, 0));
            db.Sql(Sql.Pool(820047, -224, 12.15, -64, 2156, 820018, 1, 1, 300, 0));
            db.Sql("UPDATE spawnpool SET mode=2 WHERE id IN (820046,820047);");
        }

        public static void Down(MigrationBuilder db) =>
            db.Sql("DELETE FROM spawnpool WHERE id IN (820046,820047);");
    }
}
