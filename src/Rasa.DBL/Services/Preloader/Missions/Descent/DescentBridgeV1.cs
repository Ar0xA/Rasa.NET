using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentBridgeV1
    {
        private const string Mission = "mission_id=1772 AND content_revision='" + DescentMissionDataV1.Revision + "'";

        public static void Up(MigrationBuilder db)
        {
            // The deck and the floor beneath it share the same horizontal approach.
            db.Sql($"UPDATE mission_area SET extent_y=2 WHERE {Mission} AND area_id=2;");
            DescentMissionDataV1.Existing(db, 1772).Evidence(4, MissionEvidenceSourceKind.Reconstruction,
                "repository:DescentBridgeV1",
                "ESTIMATE. Use 2 m above and below y=167.1 for entrance discovery on the bridge. The lower floor at y=162.65 must not count.", 0.3);
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql($"DELETE FROM mission_evidence WHERE {Mission} AND evidence_id=4;");
            db.Sql($"UPDATE mission_area SET extent_y=6 WHERE {Mission} AND area_id=2;");
        }
    }
}
