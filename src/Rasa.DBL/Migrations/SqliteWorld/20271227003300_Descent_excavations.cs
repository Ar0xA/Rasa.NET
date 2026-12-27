using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003300_Descent_excavations")]
    public class Descent_excavations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentExcavationsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentExcavationsV1.Down(migrationBuilder);
        }
    }
}
