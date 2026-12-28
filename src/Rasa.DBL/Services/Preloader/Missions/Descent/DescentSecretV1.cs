using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentSecretV1
    {
        private const uint Mission = 1772, Grotto = 1823, Bowers = 510194;

        public static void Up(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, Mission, "The Secret of Sanctus Grotto", 17663, Bowers, Bowers, 50);
            m.Reward(150000, 12500, new uint[] { 120579, 120580, 120581, 120582 });
            uint[] order = { 1, 3, 2, 4, 5, 8, 7, 6 };
            uint[] names = { 17700, 17698, 17702, 17704, 17727, 17742, 17731, 17729 };
            for (var i = 0; i < order.Length; i++)
            {
                var id = order[i];
                m.Objective(id, names[i], names[i] + 1, (uint)i,
                    i == 0 ? MissionObjectiveState.Incomplete : MissionObjectiveState.Inactive);
                m.Transition(id);
            }
            for (var i = 1; i < order.Length; i++)
            {
                m.Action(order[i - 1], 1, MissionActionKind.RevealObjective, targetObjective: order[i]);
                m.Action(order[i - 1], 2, MissionActionKind.ActivateObjective, targetObjective: order[i],
                    state: MissionObjectiveState.Incomplete);
            }
            m.Action(6, 1, MissionActionKind.GrantReward, reward: 1);

            void Visit(uint id, double x, double y, double z, double radius, double height)
            {
                m.Area(id, Grotto, x, y, z, radius, height);
                m.EnterArea(id, id);
                m.Indicator(id, 1, x, y, z, radius, Grotto);
            }

            Visit(1, -21, 183.86, -48, 10, 9);
            Visit(3, 30, 176.06, -286, 22, 10);
            Visit(2, 100, 167.10, -286, 14, 6);
            // Credit entering the opened doorway, including a squad mate's solution.
            Visit(4, 198, 172.13, -286, 8, 5);
            m.Progress(5, MissionProgressEventKind.SpawnPoolCleared, 820054, null);
            m.Indicator(5, 1, 244, 170.93, -284, 6, Grotto);
            m.Progress(8, MissionProgressEventKind.LogosAcquired, 402, null);
            m.Indicator(8, 1, 258.45, 173.61, -283.98, 5, Grotto);
            Visit(7, 351, 185.81, -265, 9, 6);
            Visit(6, 312, 203.81, -183, 5, 3);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1772",
                "17663-17667, 17698-17705, 17727-17732 and 17742-17743. Bowers, hidden path, puzzle, Protector and soldiers, artifact and rear exit.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto",
                "Bowers on entry and return, 12500 credits, rare Stealth legs or Motor Assist, Reflective or Hazmat chest, Logos after the fight.");
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentSecretV1",
                "ESTIMATE. Area centers and extents, objective order 1/3/2/4/5/8/7/6, whole pool 820054, Function 402 as artifact, 150000 XP and templates 120579-120582.", 0.3);
            var scene = Abyss.AbyssObjectivesV1.Sequence(Grotto);
            scene.ExistingFactObjectiveIds = new() { 5, 8 };
            scene.Actors["protector"] = new SceneActorDefinition("protector", SceneActorKind.PublicSpawn, 820054);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db) => DescentMissionDataV1.Remove(db, Mission);
    }
}
