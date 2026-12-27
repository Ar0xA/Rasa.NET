using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227002700_Descent_waves")]
    public class Descent_waves : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentWavesV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentWavesV1.Down(migrationBuilder);
        }
    }
}
