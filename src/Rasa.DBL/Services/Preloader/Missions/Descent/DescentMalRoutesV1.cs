using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Services.Preloader.Missions.Abyss;

namespace Rasa.Services.Preloader.Missions.Descent
{
    /// <summary>Three local passages described by Ellatha. The exact landings are estimates on
    /// separate client floors. See docs/descent-research.md for approaches in both directions.</summary>
    public static class DescentMalRoutesV1
    {
        private static readonly AbyssPassageV1[] Passages =
        {
            new(2047, 936, "Mal Dys Lower", new(647.3f, 366.72f, 104),
                "Mal Dys junction to Lower", new(659.07f, 421.8f, 254.93f)),
            new(2047, 938, "Mal Dys junction to Block AA-23", new(647, 421.86f, 255),
                "Block AA-23 to junction", new(536.6f, 407.89f, 220.93f)),
            new(2047, 940, "Block AA-23 to quarters", new(547.73f, 407.88f, 220.93f),
                "Mal Dys quarters", new(408.6f, 377.8f, 305.2f))
        };

        public static void Up(MigrationBuilder db)
        {
            foreach (var passage in Passages)
                passage.Up(db);
            Contacts(db, true);
        }

        public static void Down(MigrationBuilder db)
        {
            Contacts(db, false);
            foreach (var passage in Passages)
                passage.Down(db);
        }

        private static void Contacts(MigrationBuilder db, bool forward)
        {
            // Preserve the float X coordinates of MissionNpcSpawnpoolPreloader and corrected standing heights.
            Move("spawnpool", "map_context_id=2047 AND id=510155 AND creature_1_id=510155",
                (543.9f, 471.12, 401.5), (382, 387.6, 277));
            Move("spawnpool", "map_context_id=2047 AND id=510156 AND creature_1_id=510156",
                (540.2f, 471.72, 401.5), (545, 417.6, 164));
            Move("mission_indicator", $"content_revision='{DescentMissionDataV1.Revision}' AND mission_id=1465 AND objective_id=1 AND indicator_id=1000000001",
                (540.2, 471.72, 401.5), (545, 417.6, 164));

            void Move(string table, string key, (double X, double Y, double Z) old, (double X, double Y, double Z) room)
            {
                var (from, to) = forward ? (old, room) : (room, old);
                db.Sql(System.FormattableString.Invariant(
                    $"UPDATE {table} SET pos_x={to.X:R},pos_y={to.Y:R},pos_z={to.Z:R} WHERE {key} AND ABS(pos_x-{from.X:R})<0.001 AND ABS(pos_y-{from.Y:R})<0.001 AND ABS(pos_z-{from.Z:R})<0.001;"));
            }
        }
    }
}
