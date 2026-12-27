using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003200_Descent_shafts")]
    public class Descent_shafts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentShaftsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentShaftsV1.Down(migrationBuilder);
        }
    }
}
