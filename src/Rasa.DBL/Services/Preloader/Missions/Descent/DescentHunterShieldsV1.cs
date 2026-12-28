using Microsoft.EntityFrameworkCore.Migrations;

namespace Rasa.Services.Preloader.Missions.Descent
{
    // Kai Zul and Sarbuk were added after More_hunter_shields.
    public static class DescentHunterShieldsV1
    {
        public static void Up(MigrationBuilder db)
        {
            db.Sql("INSERT INTO creature_appearance (id, slot_id, Class_id, color) " +
                "SELECT c.id, 13, 10171, 1 FROM creature c " +
                "WHERE c.id IN (820027, 820039) AND c.class_id IN (10166, 10327) " +
                "AND NOT EXISTS (SELECT 1 FROM creature_appearance a WHERE a.id = c.id AND a.slot_id = 13);");
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql("DELETE FROM creature_appearance WHERE id IN (820027, 820039) " +
                "AND slot_id = 13 AND Class_id = 10171 AND color = 1;");
        }
    }
}
