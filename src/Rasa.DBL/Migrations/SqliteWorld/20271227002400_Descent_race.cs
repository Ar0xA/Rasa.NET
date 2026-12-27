using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002400_Descent_race")]
    public class Descent_race : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentRaceV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentRaceV1.Down(migrationBuilder);
        }
    }
}
