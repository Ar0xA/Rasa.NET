using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000200_Descent_officers_club")]
    public class Descent_officers_club : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentOfficersClubV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentOfficersClubV1.Down(migrationBuilder);
        }
    }
}
