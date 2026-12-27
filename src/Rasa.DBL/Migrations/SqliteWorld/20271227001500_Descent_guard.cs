using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001500_Descent_guard")]
    public class Descent_guard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentGuardV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentGuardV1.Down(migrationBuilder);
        }
    }
}
