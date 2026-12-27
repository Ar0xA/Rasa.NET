using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Scenes;
using Rasa.Missions.Runtime;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentSeismicV1
    {
        private static readonly (string Role, uint Package, ScenePosition At)[] Consoles =
        {
            ("upper", 1774, new(182.67f, 282.2f, 115.2f)),
            ("lower", 1775, new(222.9f, 272.3f, 128.2f)),
            ("master", 1776, new(254, 282.2f, 116.93f))
        };

        public static void Up(MigrationBuilder db)
        {
            // The tunnel ramp leads to the control room with all three monitor banks.
            db.Sql("UPDATE spawnpool SET pos_x=157.84,pos_y=239.84,pos_z=40.16 WHERE id=820021 AND creature_1_id=820021 AND map_context_id=2047;");
            Add(db, 1488, 13287, 13292, false);
            Add(db, 1550, 14034, 14039, true);
        }

        private static void Add(MigrationBuilder db, uint id, uint title, uint firstText, bool charm)
        {
            var m = new DescentMissionDataV1(db, id, "Seismic Situation", title, 510158, null, 46);
            m.Prerequisite(1470);
            m.FlagPrerequisite(1470001, charm ? 1U : 2U, charm ? "Returned the armor" : "Reported only the note", 2);
            m.RadioCompletion();
            m.Reward(280000, 9400, new uint[] { 26687, 22465, 122508, 45976 });
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.Dialogue = new();
            if (charm)
                scene.Supply(id, "lucky-charm", 111199);

            // The three objective conversations have separate packages. Any order, one payout.
            for (uint i = 0; i < Consoles.Length; i++)
            {
                var (role, package, at) = Consoles[i];
                uint step = i + 1, text = firstText + 3 * i;
                m.Objective(step, text, text + 1, i, MissionObjectiveState.Incomplete);
                m.Transition(step);
                m.Conversation(step, package);
                m.Action(step, 1, MissionActionKind.GrantReward, reward: 1);
                m.Indicator(step, 1, at.X, at.Y, at.Z, 5);
                scene.Dialogue.Add(new(step, package, 1, transitionId: 1));
                scene.Actors[role] = new SceneActorDefinition(role, SceneActorKind.Object, 10519, at,
                    Conversation: new SceneObjectConversation(id, step, package, step));
                scene.Sequences[0].World.Add(new EnsureActorIntent($"create-{role}", role));
            }

            m.Evidence(1, MissionEvidenceSourceKind.Client, $"native:missionconversation/{id}",
                $"Texts {title}-{title + 4}. Upper, lower and master consoles {firstText}-{firstText + 8}, packages 1774-1776 flag 1. Only 14036 mentions the lucky charm.");
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentSeismicV1",
                "ESTIMATE. Level 46. Returning armor unlocks 1550 with temporary 111199, withholding it unlocks 1488. Dobeck near the tunnel entrance. Three 10519 keyboards by the monitor banks in room 7047, any order. Reward templates and same payout for both.", 0.3);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Seismic_Situation",
                "Crowley after Take it or Leave it. Bane tunnels, three consoles, radio reward, 280000 XP, 9400 credits, four armor options.", 0.5);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, 1550);
            DescentMissionDataV1.Remove(db, 1488);
            db.Sql("UPDATE spawnpool SET pos_x=109,pos_y=253.8,pos_z=445 WHERE id=820021 AND creature_1_id=820021 AND map_context_id=2047;");
        }
    }
}
