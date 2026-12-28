using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227004100_Descent_hunter_shields")]
    public class Descent_hunter_shields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentHunterShieldsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentHunterShieldsV1.Down(migrationBuilder);
        }
    }
}
