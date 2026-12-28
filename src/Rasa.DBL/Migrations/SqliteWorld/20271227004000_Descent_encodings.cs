using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.SqliteWorld
{
    [DbContext(typeof(SqliteWorldContext))]
    [Migration("20271227004000_Descent_encodings")]
    public class Descent_encodings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentEncodingsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentEncodingsV1.Down(migrationBuilder);
        }
    }
}
