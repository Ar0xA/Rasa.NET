using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003400_Descent_warnets")]
    public class Descent_warnets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentWarnetsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentWarnetsV1.Down(migrationBuilder);
        }
    }
}
