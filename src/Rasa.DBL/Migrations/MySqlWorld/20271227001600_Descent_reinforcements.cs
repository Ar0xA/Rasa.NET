using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227001600_Descent_reinforcements")]
    public class Descent_reinforcements : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentReinforcementsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentReinforcementsV1.Down(migrationBuilder);
        }
    }
}
