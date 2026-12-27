using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002600_Descent_distraction")]
    public class Descent_distraction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentDistractionV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentDistractionV1.Down(migrationBuilder);
        }
    }
}
