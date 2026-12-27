using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002800_Descent_holding")]
    public class Descent_holding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentHoldingV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentHoldingV1.Down(migrationBuilder);
        }
    }
}
