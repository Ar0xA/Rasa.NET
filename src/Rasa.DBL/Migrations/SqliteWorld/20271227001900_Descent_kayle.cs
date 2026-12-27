using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001900_Descent_kayle")]
    public class Descent_kayle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentKayleV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentKayleV1.Down(migrationBuilder);
        }
    }
}
