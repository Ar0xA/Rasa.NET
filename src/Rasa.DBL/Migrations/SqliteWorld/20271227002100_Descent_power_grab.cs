using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002100_Descent_power_grab")]
    public class Descent_power_grab : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentPowerGrabV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentPowerGrabV1.Down(migrationBuilder);
        }
    }
}
