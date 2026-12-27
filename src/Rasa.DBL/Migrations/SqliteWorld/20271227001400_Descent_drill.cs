using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001400_Descent_drill")]
    public class Descent_drill : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentDrillV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentDrillV1.Down(migrationBuilder);
        }
    }
}
