using Microsoft.EntityFrameworkCore.Migrations;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentGrottoV1
    {
        public static void Up(MigrationBuilder db)
        {
            // Client entrance marker and the matching cavern entrance meshes (6977) on both sides.
            db.Sql("INSERT INTO map_link (id,map_context_id,pos_x,pos_y,pos_z,radius,dest_map_context_id,dest_pos_x,dest_pos_y,dest_pos_z,dest_rotation,kind,enabled,comment) VALUES " +
                "(820103,2047,-570.35,629.95,718.4,4,1823,438,234.95,-168,-1.57,1,1,'Descent to Sanctus Grotto')," +
                "(820104,1823,438,234.95,-168,4,2047,-570.35,629.95,718.4,1.57,1,1,'Sanctus Grotto to Descent');");
            // The seeded graveyard at the medic has no local pad partner. Squad revival uses
            // the hospital's name but places the player back at the entrance.
            Graveyard(db, 1, 5);
        }

        public static void Down(MigrationBuilder db)
        {
            Graveyard(db, 5, 1);
            db.Sql("DELETE FROM map_link WHERE id IN (820103,820104);");
        }

        private static void Graveyard(MigrationBuilder db, int before, int after) =>
            db.Sql($"UPDATE teleporter SET type={after} WHERE id=595 AND map_context_id=1823 AND class_id=0 AND type={before} AND description='MIS_INDRACAVERNS_GRAVEYARD';");
    }
}
