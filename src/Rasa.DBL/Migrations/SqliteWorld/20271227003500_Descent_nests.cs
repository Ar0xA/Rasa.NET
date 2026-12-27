using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003500_Descent_nests")]
    public class Descent_nests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentNestsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentNestsV1.Down(migrationBuilder);
        }
    }
}
