using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227003800_Descent_secret")]
    public class Descent_secret : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentSecretV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentSecretV1.Down(migrationBuilder);
        }
    }
}
