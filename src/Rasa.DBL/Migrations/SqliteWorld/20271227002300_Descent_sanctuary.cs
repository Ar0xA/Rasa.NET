using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002300_Descent_sanctuary")]
    public class Descent_sanctuary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentSanctuaryV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentSanctuaryV1.Down(migrationBuilder);
        }
    }
}
