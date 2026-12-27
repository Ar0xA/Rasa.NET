using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227001800_Descent_tenacity")]
    public class Descent_tenacity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentTenacityV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentTenacityV1.Down(migrationBuilder);
        }
    }
}
