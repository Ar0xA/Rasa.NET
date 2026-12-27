using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002500_Descent_sides")]
    public class Descent_sides : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentSidesV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentSidesV1.Down(migrationBuilder);
        }
    }
}
