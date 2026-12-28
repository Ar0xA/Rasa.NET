using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003600_Descent_holograms")]
    public class Descent_holograms : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentHologramsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentHologramsV1.Down(migrationBuilder);
        }
    }
}
