using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentPowerGrabV1
    {
        private const uint Mission = 1502, Scout = 820042, Outpost = 2163, Blown = 1;
        private static readonly (ScenePosition Generator, ScenePosition Device)[] Sites =
        {
            (new(287, 24.5f, -95.2f), new(285, 24.5f, -95.2f)),
            (new(334.33f, 32.5f, -277.47f), new(336.33f, 32.5f, -277.47f)),
            (new(421.07f, 32, -282.87f), new(421.07f, 32, -284.87f))
        };

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Scout, "Scout McCallister", 9709, 510159, 191.53, 24.5, -10.13);
            db.Sql("UPDATE spawnpool SET map_context_id=2163 WHERE id=820042;");
            var m = new DescentMissionDataV1(db, Mission, "Power Grab", 13415, Scout, Scout, 45);
            m.Reward(150000, 7200, new uint[] { 19822, 24623, 33620, 39747 });
            m.Scenario(Blown, "Bane generators destroyed", 3);
            m.Objective(1, 13420, 13421, 0, MissionObjectiveState.Incomplete, counterTextId: 13422);
            m.Transition(1);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            var scene = new MissionSceneDefinition
            {
                Script = "data.sequence",
                MapContextId = Outpost,
                BoundMapContextId = Outpost
            };
            var start = new SceneSequenceDefinition();
            scene.Sequences[0] = start;
            for (uint site = 1; site <= Sites.Length; site++)
            {
                // One signal advances both the distinct-site counter and the site's own client row.
                uint objective = site + 1, title = 13668 + 2 * (site - 1);
                var (at, deviceAt) = Sites[site - 1];
                m.Progress(1, MissionProgressEventKind.ScenarioEvent, site, 3, counter: Blown, trigger: site);
                m.Indicator(1, site, at.X, at.Y, at.Z, 6, Outpost);
                m.Objective(objective, title, title + 1, site, MissionObjectiveState.Incomplete);
                m.Transition(objective);
                m.Progress(objective, MissionProgressEventKind.ScenarioEvent, site, null, counter: Blown);
                m.NamedIndicator(objective, 243, at.X, at.Y, at.Z, 6, Outpost);

                var generator = $"generator-{site}";
                var device = $"device-{site}";
                scene.Actors[generator] = new SceneActorDefinition(generator, SceneActorKind.Object, 20594, at,
                    InitiallyInteractable: false, InitialObjectState: 186, NameOverrideId: 245,
                    Destruction: new SceneObjectDestruction(Mission, objective, site, 100, 2));
                scene.Actors[device] = new SceneActorDefinition(device, SceneActorKind.Object, 7334, deviceAt,
                    InitialObjectState: 119, UseAction: new SceneObjectAction(Mission, objective, site, 1));
                start.World.Add(new EnsureActorIntent($"create-{generator}", generator));
                start.World.Add(new EnsureActorIntent($"create-{device}", device));
                scene.Sequences[site] = new SceneSequenceDefinition
                {
                    World =
                    {
                        new RemoveActorIntent($"remove-{device}", device),
                        new TransitionObjectStateIntent($"destroy-{generator}", generator, 2)
                    },
                    Signals = { new SceneMissionSignal(Mission, Blown, site) }
                };
            }

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1502",
                "13415-13422, 13668-13673. Three generators. Scout name 9709. Marker 243. Usabledata 20594 FX 186 to 2, alternate mesh 30184. Device 7334 state 119 argument 1.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Power_Grab",
                "Scout McCallister in Outpost Inferno, briefing and debriefing. 7200 credits, Bio and Graviton legs, Mech and Stealth helmets.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/",
                "Level 45 in the Descent list.", 0.5);
            m.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentPowerGrabV1",
                "ESTIMATE. Independent offer, Chen appearance, positions and 6 m markers. Small generators with device-only destruction, 100 HP, device removed, squad credit as in 1427. Tenacity XP, one V03 uncommon choice as in Abyss.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            foreach (var table in new[] { "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id={Scout};");
        }
    }
}
