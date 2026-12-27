using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227000600_Descent_mal_dys")]
    public class Descent_mal_dys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentMalDysV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentMalDysV1.Down(migrationBuilder);
        }
    }
}
