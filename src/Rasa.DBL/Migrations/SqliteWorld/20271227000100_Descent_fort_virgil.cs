using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000100_Descent_fort_virgil")]
    public class Descent_fort_virgil : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentFortVirgilV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentFortVirgilV1.Down(migrationBuilder);

            // SQLite stores the original Single X/Z values widened to REAL.
            // Restore those exact values after V1 writes the rounded coordinates.
            // A later migration's Down would run before V1 and be overwritten.
            migrationBuilder.Sql(@"
                UPDATE spawnpool SET pos_z=-665.0999755859375
                WHERE id=510153 AND map_context_id=2047 AND pos_x=-315.5 AND pos_y=737.4 AND pos_z=-665.1;
                UPDATE spawnpool SET pos_z=-660.7000122070312
                WHERE id=510154 AND map_context_id=2047 AND pos_x=-315.5 AND pos_y=737.4 AND pos_z=-660.7;
                UPDATE spawnpool SET pos_x=-319.8999938964844, pos_z=-665.0999755859375
                WHERE id=510157 AND map_context_id=2047 AND pos_x=-319.9 AND pos_y=737.4 AND pos_z=-665.1;
                ");
        }
    }
}
