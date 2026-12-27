using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001200_Descent_wolves")]
    public class Descent_wolves : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentWolvesV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentWolvesV1.Down(migrationBuilder);
        }
    }
}
