using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003000_Descent_ford")]
    public class Descent_ford : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentFordV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentFordV1.Down(migrationBuilder);
        }
    }
}
