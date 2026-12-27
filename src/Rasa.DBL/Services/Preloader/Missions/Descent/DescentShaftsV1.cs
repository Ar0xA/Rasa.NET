using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Services.Preloader.Missions.Abyss;

namespace Rasa.Services.Preloader.Missions.Descent
{
    /// <summary>ESTIMATE 0.3. Terrain covers the two shafts into the same tunnel.
    /// Allow recovery at either end without leaving the running Grotto copy.</summary>
    public static class DescentShaftsV1
    {
        private static readonly AbyssPassageV1 North = new(1823, 1000,
            "Grotto north excavation to tunnel", new(60, 158.75f, -87),
            "Grotto tunnel to north excavation", new(60, 145, -87));

        private static readonly AbyssPassageV1 South = new(1823, 1002,
            "Grotto south excavation to tunnel", new(60, 158.88f, -136),
            "Grotto tunnel to south excavation", new(60, 144.97f, -136));

        public static void Up(MigrationBuilder db)
        {
            North.Up(db);
            South.Up(db);
        }

        public static void Down(MigrationBuilder db)
        {
            South.Down(db);
            North.Down(db);
        }
    }
}
