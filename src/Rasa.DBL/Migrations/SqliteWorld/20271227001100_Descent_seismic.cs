using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227001100_Descent_seismic")]
    public class Descent_seismic : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentSeismicV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentSeismicV1.Down(migrationBuilder);
        }
    }
}
