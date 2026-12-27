using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001700_Descent_outpost")]
    public class Descent_outpost : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentOutpostV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentOutpostV1.Down(migrationBuilder);
        }
    }
}
