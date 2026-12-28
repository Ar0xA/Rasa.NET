using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003900_Descent_bridge")]
    public class Descent_bridge : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentBridgeV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentBridgeV1.Down(migrationBuilder);
        }
    }
}
