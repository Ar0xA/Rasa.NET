using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000700_Descent_mal_routes")]
    public class Descent_mal_routes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentMalRoutesV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentMalRoutesV1.Down(migrationBuilder);
        }
    }
}
