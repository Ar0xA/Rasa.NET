using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227002900_Descent_grotto")]
    public class Descent_grotto : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentGrottoV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentGrottoV1.Down(migrationBuilder);
        }
    }
}
