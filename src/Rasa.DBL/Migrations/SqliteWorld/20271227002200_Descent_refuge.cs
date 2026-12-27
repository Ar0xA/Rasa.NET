using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002200_Descent_refuge")]
    public class Descent_refuge : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentRefugeV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentRefugeV1.Down(migrationBuilder);
        }
    }
}
