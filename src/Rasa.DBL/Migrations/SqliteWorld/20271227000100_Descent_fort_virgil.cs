using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000100_Descent_fort_virgil")]
    public class Descent_fort_virgil : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentFortVirgilV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentFortVirgilV1.Down(migrationBuilder);
        }
    }
}
