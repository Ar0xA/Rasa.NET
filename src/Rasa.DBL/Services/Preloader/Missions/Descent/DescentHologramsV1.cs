using Microsoft.EntityFrameworkCore.Migrations;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Bridge mistake encounter. ESTIMATE 0.3 for gunner selection and level 50 tuning.
    // The client has a holographic gunner model and animates the standard Forean shot.
    public static class DescentHologramsV1
    {
        public static void Up(MigrationBuilder db)
        {
            db.Sql(Sql.Action(820053, "Sanctus Forean hologram weapon 1/116", 1, 116, 1, 20, 2500, 0, 293, 440, 1));
            db.Sql(Sql.Creature(820053, "Holographic Forean Gunner - Sanctus bridge", 25604, 50, 13200, 0, 820053));
            db.Sql(Sql.Stat(820053, 13200, 560));
            db.Sql("INSERT INTO creature_appearance (id, slot_id, Class_id, color) VALUES (820053, 13, 6238, 1);");
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql("DELETE FROM creature_appearance WHERE id=820053 AND slot_id=13;");
            db.Sql("DELETE FROM creature_stat WHERE id=820053;");
            db.Sql("DELETE FROM creature WHERE id=820053;");
            db.Sql("DELETE FROM creature_action WHERE id=820053;");
        }
    }
}
