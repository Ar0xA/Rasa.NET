using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227003500_Descent_nests")]
    public class Descent_nests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentNestsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentNestsV1.Down(migrationBuilder);
        }
    }
}
