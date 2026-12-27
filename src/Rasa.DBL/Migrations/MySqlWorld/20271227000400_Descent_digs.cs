using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227000400_Descent_digs")]
    public class Descent_digs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentDigsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentDigsV1.Down(migrationBuilder);
        }
    }
}
