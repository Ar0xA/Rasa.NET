using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentExcavationsV1
    {
        private const uint Mission = 1771, Grotto = 1823;

        public static void Up(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, Mission, "Baneful Excavations", 17658, null, null, 50);
            m.Area(10, Grotto, 250, 193, -156, 13, 6);
            m.Area(11, Grotto, 311, 155.29, -33, 12, 6);
            m.RadioOfferAndCompletion(new(MissionOfferSourceKind.ServerEvent, "area.enter:10", Grotto),
                new(MissionOfferSourceKind.ServerEvent, "area.enter:11", Grotto));
            m.Reward(150000, 10000, new uint[] { 120571, 120572, 120573, 120574 });

            uint[] order = { 1, 3, 2, 6, 4, 5 };
            for (uint i = 0; i < order.Length; i++)
            {
                var title = 17706 + 2 * i;
                m.Objective(order[i], title, title + 1, i, i == 0 ? MissionObjectiveState.Incomplete : MissionObjectiveState.Inactive);
                m.Transition(order[i]);
            }
            for (int i = 1; i < order.Length; i++)
                Next(order[i - 1], order[i]);
            m.Action(5, 1, MissionActionKind.GrantReward, reward: 1);

            Visit(1, 184, 160.68, -19, 26, 7);
            // A transfer lands inside the tunnel. Leave enough distance for an actual
            // outside-to-inside movement, and keep both cylinders below the valley.
            m.Area(3, Grotto, 60, 145, -130, 4.5, 3);
            m.EnterArea(3, 3);
            m.Indicator(3, 1, 60, 158.88, -136, 3, Grotto);
            m.Area(7, Grotto, 59, 145, -81, 4.5, 3);
            m.Transition(3, 2, 2);
            m.EnterArea(3, 7, 2);
            Next(3, 2, 2);
            m.Indicator(3, 2, 60, 158.75, -87, 3, Grotto);
            Visit(2, 11, 144.82, -125, 10, 4);
            Visit(6, 105, 179.93, -177.5, 12, 5);

            var scene = Abyss.AbyssObjectivesV1.Sequence(Grotto);
            scene.BoundMapContextId = Grotto;
            m.Scenario(1, "Excavation controls", 2);
            Switch(4, 1, "field", new(117, 178.54f, -158.5f));
            Switch(5, 2, "targeting", new(114, 178.12f, -141.5f));

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1771",
                "17658-17662 and 17706-17717. Two holes, underground search, operations centre, field and targeting. Scenery 10422 and 10424. Bane switch 7468 states 55 and 56, argument 1.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Baneful_Excavations",
                "HQ briefing and debriefing, level 50, 10000 credits.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto",
                "Radio in the first or second cave. Drop, search, disable field and reprogram. Graviton and Bio legs, Stealth and Mech helmets.", 0.5);
            m.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentExcavationsV1",
                "ESTIMATE. Independent cave offers, surveyed areas, markers and switch placements, two Bane switches at the bunker, shared Stalker allegiance, Ford XP and rare choices 120571-120574.", 0.3);
            m.Enable(scene);

            void Next(uint objective, uint next, uint transition = 1)
            {
                m.Action(objective, 1, MissionActionKind.RevealObjective, targetObjective: next, transition: transition);
                m.Action(objective, 2, MissionActionKind.ActivateObjective, targetObjective: next,
                    state: MissionObjectiveState.Incomplete, transition: transition);
            }

            void Visit(uint objective, double x, double y, double z, double radius, double height)
            {
                m.Area(objective, Grotto, x, y, z, radius, height);
                m.EnterArea(objective, objective);
                m.Indicator(objective, 1, x, y, z, radius, Grotto);
            }

            void Switch(uint objective, uint step, string role, ScenePosition at)
            {
                m.Progress(objective, MissionProgressEventKind.ScenarioEvent, step, null, counter: 1);
                m.Indicator(objective, 1, at.X, at.Y, at.Z, 4, Grotto);
                scene.Actors[role] = new SceneActorDefinition(role, SceneActorKind.Object, 7468, at,
                    InitialObjectState: 55, UseAction: new SceneObjectAction(Mission, objective, step, 1));
                scene.Sequences[0].World.Add(new EnsureActorIntent($"create-{role}", role));
                scene.Sequences[step] = new SceneSequenceDefinition
                {
                    World =
                    {
                        new TransitionObjectStateIntent($"set-{role}", role, 56),
                        new SetInteractionIntent($"disable-{role}", role, false)
                    },
                    Signals = { new SceneMissionSignal(Mission, 1, step) }
                };
            }
        }

        public static void Down(MigrationBuilder db) => DescentMissionDataV1.Remove(db, Mission);
    }
}
