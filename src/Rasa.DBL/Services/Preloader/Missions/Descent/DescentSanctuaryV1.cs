using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Services.Preloader.Missions.Abyss;

namespace Rasa.Services.Preloader.Missions.Descent
{
    /// <summary>ESTIMATE 0.3. The two closed Eloh corridor ends have no connecting client floor.
    /// Keep travel local to the squad copy, with the chamber pad clear of the projector.</summary>
    public static class DescentSanctuaryV1
    {
        private static readonly AbyssPassageV1 Crossing = new(2156, 942,
            "Refuge tunnel to Eloh Sanctuary", new(-67, 11, 56),
            "Eloh Sanctuary to Refuge tunnel", new(-29, 10.96f, 47));

        public static void Up(MigrationBuilder db) => Crossing.Up(db);

        public static void Down(MigrationBuilder db) => Crossing.Down(db);
    }
}
