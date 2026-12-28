using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentEncodingsV1
    {
        private const string Mission = "mission_id=1471 AND content_revision='" + DescentMissionDataV1.Revision + "'";
        private const string Original = "\"creatureIds\":[820018]";
        private const string Upper = "\"creatureIds\":[820018,531024],\"spawnPoolIds\":[820018,531137,531143,531151,531152,531161,531168]";

        public static void Up(MigrationBuilder db)
        {
            // 531024 also appears on the road and across Descent. Only the six
            // Upper Resonator garrisons and the existing mission pool qualify.
            db.Sql($"UPDATE mission_scene_binding SET bindings=REPLACE(bindings,'{Original}','{Upper}') WHERE {Mission};");
            DescentMissionDataV1.Existing(db, 1471).Evidence(4, MissionEvidenceSourceKind.Reconstruction,
                "repository:DescentEncodingsV1",
                "ESTIMATE. Client 13073 and 14219 specify soldiers around Mal Dys. Include Thrax Soldiers at control point 36 with the same personal drop as 820018.", 0.3);
        }

        public static void Down(MigrationBuilder db)
        {
            db.Sql($"DELETE FROM mission_evidence WHERE {Mission} AND evidence_id=4;");
            db.Sql($"UPDATE mission_scene_binding SET bindings=REPLACE(bindings,'{Upper}','{Original}') WHERE {Mission};");
        }
    }
}
