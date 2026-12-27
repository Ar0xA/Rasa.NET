using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003100_Descent_stalkers")]
    public class Descent_stalkers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentStalkersV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentStalkersV1.Down(migrationBuilder);
        }
    }
}
