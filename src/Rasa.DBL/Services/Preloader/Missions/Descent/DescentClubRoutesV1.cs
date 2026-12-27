using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Services.Preloader.Missions.Crucible;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    /// <summary>Fort Virgil has rock above the apparent landing pad drop and two disconnected escort floors.</summary>
    public static class DescentClubRoutesV1
    {
        private const uint Tunnel = 1001, Sara = 820008;
        private const string Revision = DescentMissionDataV1.Revision;
        private const string Daughter = "mission_id=1351 AND content_revision='" + Revision + "'";
        private const string Leap = "mission_id=1348 AND content_revision='" + Revision + "'";

        // Cannell accepts the next mission at the telechute return point, 5.1 m from the marker.
        // AreaEntered requires a crossing from outside on the first walk to the pad.
        private static void ArrivalRadius(MigrationBuilder db, int radius)
        {
            const string mission = "mission_id=1359 AND content_revision='" + Revision + "'";
            db.Sql($"UPDATE mission_area SET radius={radius} WHERE {mission} AND area_id=1;");
            db.Sql($"UPDATE mission_indicator SET radius={radius} WHERE {mission} AND objective_id=1;");
        }

        public static void Up(MigrationBuilder db)
        {
            // Real client at the pad lip (-335,-611) stood at 737.49 and peaked at 739.50.
            // Detect the airborne part. The old below-ground volume was inside a wall.
            db.Sql($"UPDATE mission_area SET pos_x=-335,pos_y=740,pos_z=-611,radius=4,extent_y=1.75 WHERE {Leap} AND area_id=1;");
            db.Sql($"UPDATE mission_indicator SET pos_x=-335,pos_y=737.49,pos_z=-611,radius=4 WHERE {Leap} AND objective_id IN (1,3,5);");
            var m = DescentMissionDataV1.Existing(db, 1351);
            // Optional server event on leaving the lower pad. Reuse the client's hidden escort title.
            m.Objective(Tunnel, 11129, 11130, 4, MissionObjectiveState.Inactive, required: false);
            m.Transition(Tunnel);
            m.Area(3, 2047, -328, 714, -653, 10, 6);
            m.EnterArea(Tunnel, 3);
            m.Action(3, 3, MissionActionKind.RevealObjective, targetObjective: Tunnel);
            m.Action(3, 4, MissionActionKind.ActivateObjective, targetObjective: Tunnel, state: MissionObjectiveState.Incomplete);
            m.Scenario(23, "Sara enters the tunnel", 0);
            m.Action(Tunnel, 1, MissionActionKind.StartScenario, scenario: 23);
            ArrivalRadius(db, 3);
            Bind(db, true);
            db.Sql($"UPDATE mission_evidence SET reconstruction_note=REPLACE(reconstruction_note,'Pad fall volume','Jump above pad edge') WHERE {Leap} AND evidence_id=2;");
            db.Sql($"UPDATE mission_evidence SET reconstruction_note=REPLACE(reconstruction_note,'Personal escort.', 'Personal escort with tunnel handoff.') WHERE {Daughter} AND evidence_id=2;");
        }

        private static void Bind(MigrationBuilder db, bool handoff)
        {
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.HiddenObjectiveIds = new() { 4 };
            AbyssTampeiiV1.Escort(scene, "sara", Sara, Sara, new(-282, 737.2f, -655), 21, follows: true);
            AbyssTampeiiV1.Escort(scene, "sara-arrived", Sara, Sara, new(-346, 714.6f, -694), 22, "sara");
            if (handoff)
            {
                scene.HiddenObjectiveIds.Add(Tunnel);
                AbyssTampeiiV1.Escort(scene, "sara-tunnel", Sara, Sara, new(-324, 714, -648), 23, follows: true);
                scene.Sequences[23].World.Insert(0, new RemoveActorIntent("leave-upper-fort", "sara"));
                scene.Sequences[22].World.Insert(0, new RemoveActorIntent("leave-sara-tunnel", "sara-tunnel"));
            }
            CrucibleSql.Update(db, "mission_scene_binding", 1351, Revision, "bindings",
                JsonSerializer.Serialize(scene, MissionContentCodec.Options));
        }

        public static void Down(MigrationBuilder db)
        {
            ArrivalRadius(db, 6);
            Bind(db, false);
            db.Sql($"DELETE FROM mission_action WHERE {Daughter} AND (objective_id={Tunnel} OR target_objective_id={Tunnel});");
            db.Sql($"DELETE FROM mission_scenario WHERE {Daughter} AND scenario_id=23;");
            foreach (var table in new[] { "mission_trigger", "mission_objective_transition", "mission_objective_definition" })
                db.Sql($"DELETE FROM {table} WHERE {Daughter} AND objective_id={Tunnel};");
            db.Sql($"DELETE FROM mission_area WHERE {Daughter} AND area_id=3;");
            db.Sql($"UPDATE mission_area SET pos_x=-345,pos_y=720,pos_z=-599,radius=10,extent_y=15 WHERE {Leap} AND area_id=1;");
            db.Sql($"UPDATE mission_indicator SET pos_x=-345,pos_y=737,pos_z=-602,radius=8 WHERE {Leap} AND objective_id IN (1,3,5);");
            db.Sql($"UPDATE mission_evidence SET reconstruction_note=REPLACE(reconstruction_note,'Jump above pad edge','Pad fall volume') WHERE {Leap} AND evidence_id=2;");
            db.Sql($"UPDATE mission_evidence SET reconstruction_note=REPLACE(reconstruction_note,'Personal escort with tunnel handoff.', 'Personal escort.') WHERE {Daughter} AND evidence_id=2;");
        }
    }
}
