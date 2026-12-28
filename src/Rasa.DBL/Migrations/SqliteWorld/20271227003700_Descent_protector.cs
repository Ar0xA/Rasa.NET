using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227003700_Descent_protector")]
    public class Descent_protector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentProtectorV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentProtectorV1.Down(migrationBuilder);
        }
    }
}
