using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227002000_Descent_albright")]
    public class Descent_albright : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentAlbrightV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentAlbrightV1.Down(migrationBuilder);
        }
    }
}
