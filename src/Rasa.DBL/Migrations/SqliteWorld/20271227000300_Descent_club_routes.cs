using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000300_Descent_club_routes")]
    public class Descent_club_routes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentClubRoutesV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentClubRoutesV1.Down(migrationBuilder);
        }
    }
}
