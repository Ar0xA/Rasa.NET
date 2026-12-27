using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227000900_Descent_fortuna")]
    public class Descent_fortuna : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentFortunaV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentFortunaV1.Down(migrationBuilder);
        }
    }
}
