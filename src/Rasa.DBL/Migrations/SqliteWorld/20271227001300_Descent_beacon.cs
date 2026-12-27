using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001300_Descent_beacon")]
    public class Descent_beacon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentBeaconV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentBeaconV1.Down(migrationBuilder);
        }
    }
}
