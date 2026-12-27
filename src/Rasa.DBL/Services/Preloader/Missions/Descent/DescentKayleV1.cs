using Microsoft.EntityFrameworkCore.Migrations;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Link 129 cuts across the hall. Keep Kayle on the same side as the route into the outpost.
    public static class DescentKayleV1
    {
        private const string Landing = "pos_x=189.96, pos_y=24.69, pos_z=4.02";

        public static void Up(MigrationBuilder db) => Move(db, Landing, Landing);

        // Pool coordinates were rounded to two decimals by PlateauCreatureSqlV1.
        public static void Down(MigrationBuilder db) => Move(db,
            "pos_x=188.17, pos_y=32.69, pos_z=43.98",
            "pos_x=188.1737, pos_y=32.69, pos_z=43.9795");

        private static void Move(MigrationBuilder db, string pool, string marker)
        {
            db.Sql($"UPDATE spawnpool SET {pool} WHERE id=820036 AND map_context_id=2163 AND creature_1_Id=820036;");
            db.Sql($"UPDATE mission_indicator SET {marker} WHERE mission_id=1528 AND content_revision='descent_1_16_5' AND objective_id=2 AND indicator_id=1000000002;");
        }
    }
}
