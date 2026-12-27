using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001000_Descent_dobeck")]
    public class Descent_dobeck : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentDobeckV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentDobeckV1.Down(migrationBuilder);
        }
    }
}
