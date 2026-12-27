using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Context.World;
using Rasa.Services.Preloader.Missions.Descent;

namespace Rasa.Migrations.MySqlWorld
{
    [DbContext(typeof(MySqlWorldContext))]
    [Migration("20271227000500_Descent_artifact_kits")]
    public class Descent_artifact_kits : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DescentArtifactKitsV1.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DescentArtifactKitsV1.Down(migrationBuilder);
        }
    }
}
