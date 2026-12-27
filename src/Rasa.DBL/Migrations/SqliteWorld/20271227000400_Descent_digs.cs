using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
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
