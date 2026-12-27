using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000800_Descent_merrick")]
    public class Descent_merrick : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentMerrickV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentMerrickV1.Down(migrationBuilder);
        }
    }
}
