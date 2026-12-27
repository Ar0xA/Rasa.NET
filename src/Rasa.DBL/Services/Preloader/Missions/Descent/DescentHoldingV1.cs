using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentHoldingV1
    {
        private const uint Mission = 1556, Hatch = 820043, Refuge = 2156, Parts = 111202, Detonator = 111201;
        private static readonly ScenePosition[] Sites =
        {
            new(-313, 10.96f, -111), new(-257, 10.96f, -170), new(-223, 10.96f, -158),
            new(-285, 18.96f, -19), new(-311, 11, -80), new(-223, 10.96f, -23)
        };

        public static void Up(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, Mission, "Holding Point", 14106, Hatch, Hatch, 45);
            m.Reward(280000, 9600, new uint[] { 115840, 115841, 115842, 115843 });
            m.Objective(1, 14226, 14227, 0, MissionObjectiveState.Incomplete, 14228);
            m.Objective(3, 14241, 14242, 1, MissionObjectiveState.Inactive);
            m.Objective(2, 14244, 14245, 2, MissionObjectiveState.Inactive, 14246);
            m.Objective(4, 14259, 14260, 3, MissionObjectiveState.Inactive);
            m.Scenario(1, "Distinct tunnel crates", 6);
            m.Scenario(2, "Distinct charges placed", 6);
            m.Scenario(20, "Prepare the insertion points", 0);
            m.Scenario(21, "Detonate from cover", 0);
            m.Transition(1);
            Next(1, 3);
            m.Transition(3);
            m.Conversation(3, 1938);
            m.Indicator(3, 1, -185, 1.555, 136, 5, Refuge);
            m.Action(3, 1, MissionActionKind.ConsumeMissionItem,
                itemIntent: new ConsumeMissionItemIntent("return-parts", Mission, "parts", 7, MissionItemScope.AssignmentIssued));
            m.Action(3, 2, MissionActionKind.IssueMissionItem,
                itemIntent: new IssueMissionItemIntent("issue-detonators", Mission, "charges", Detonator, 6));
            Next(3, 2, 3);
            m.Action(3, 5, MissionActionKind.StartScenario, scenario: 20);
            m.Transition(2);
            Next(2, 4);
            m.Transition(4);
            m.Area(4, Refuge, -182, 12, -64, 5, 3);
            m.Indicator(4, 1, -182, 12, -64, 5, Refuge);
            m.EnterArea(4, 4);
            m.Action(4, 1, MissionActionKind.StartScenario, scenario: 21);
            m.Action(4, 2, MissionActionKind.GrantReward, reward: 1);

            var scene = AbyssObjectivesV1.Sequence(Refuge);
            scene.Requirement = new AnyRequirement(new MissionRequirement[]
            {
                new MissionStateRequirement(1552, MissionState.Active),
                new MissionStateRequirement(1552, MissionState.Completed)
            });
            // The reference sample is returned with the six distinct finds. It gives no site credit.
            scene.Items = new() { Item("parts", Parts, 7), Item("charges", Detonator, 6) };
            scene.AcceptanceItems = new() { new IssueMissionItemIntent("reference", Mission, "parts", Parts, 1) };
            scene.Actors["west-wave"] = new SceneActorDefinition("west-wave", SceneActorKind.PublicSpawn, 820046);
            scene.Actors["east-wave"] = new SceneActorDefinition("east-wave", SceneActorKind.PublicSpawn, 820047);
            scene.Sequences[20] = new SceneSequenceDefinition();
            scene.Sequences[21] = new SceneSequenceDefinition();
            for (uint id = 1; id <= Sites.Length; id++)
            {
                var at = Sites[id - 1];
                var crate = $"parts-{id}";
                var charge = $"charge-{id}";
                for (uint step = 1; step <= 2; step++)
                {
                    m.Progress(step, MissionProgressEventKind.ScenarioEvent, id, 6, counter: step, trigger: id);
                    m.Indicator(step, id, at.X, at.Y, at.Z, 5, Refuge);
                }
                scene.Actors[crate] = new SceneActorDefinition(crate, SceneActorKind.Object, 7904, at,
                    InitialObjectState: 200, OwnerOnly: true, UseAction: new SceneObjectAction(Mission, 1, id, 1));
                scene.Sequences[0].World.Add(new EnsureActorIntent($"create-{crate}", crate));
                scene.Sequences[id] = new SceneSequenceDefinition
                {
                    Character = { new IssueMissionItemIntent($"collect-{id}", Mission, "parts", Parts, 1) },
                    World =
                    {
                        new TransitionObjectStateIntent($"open-{crate}", crate, 201),
                        new SetInteractionIntent($"disable-{crate}", crate, false)
                    },
                    Signals = { new SceneMissionSignal(Mission, 1, id) }
                };
                scene.Actors[charge] = new SceneActorDefinition(charge, SceneActorKind.Object, 7870, at,
                    InitialObjectState: 113, OwnerOnly: true, UseAction: new SceneObjectAction(Mission, 2, 10 + id, 1),
                    KeyItemTemplateId: Detonator);
                scene.Sequences[20].World.Add(new RemoveActorIntent($"clear-{crate}", crate));
                scene.Sequences[20].World.Add(new EnsureActorIntent($"create-{charge}", charge));
                scene.Sequences[10 + id] = new SceneSequenceDefinition
                {
                    Character = { new ConsumeMissionItemIntent($"plant-{id}", Mission, "charges", 1, MissionItemScope.AssignmentIssued) },
                    World =
                    {
                        new TransitionObjectStateIntent($"arm-{charge}", charge, 114),
                        new SetInteractionIntent($"disable-{charge}", charge, false)
                    },
                    Signals = { new SceneMissionSignal(Mission, 2, id) }
                };
                scene.Sequences[21].World.Add(new TransitionObjectStateIntent($"blast-{charge}", charge, 115));
            }
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1556",
                "14106-14110, 14226-14228, 14241-14246 and 14259-14260. Sample, collect, Hatch 1938 reply 1, six detonators, cover. Classes 26465 and 26464.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Holding_Point",
                "Hatch, Race to the Finish, repeated waves, six tunnel sites, return to entrance, 9600 credits and four prototype weapons.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentHoldingV1",
                "ESTIMATE. Active or completed race. Personal crates and charges at six signs, sample plus six parts, shared scripted waves, cover cylinder. XP as 1563 and prototype templates 115840-115843.", 0.3);
            m.Enable(scene);

            void Next(uint step, uint next, uint action = 1)
            {
                m.Action(step, action, MissionActionKind.RevealObjective, targetObjective: next);
                m.Action(step, action + 1, MissionActionKind.ActivateObjective, targetObjective: next, state: MissionObjectiveState.Incomplete);
            }
        }

        private static MissionItemBinding Item(string key, uint template, uint count) =>
            new(key, template, MissionItemScope.AssignmentIssued, count,
                MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove);

        public static void Down(MigrationBuilder db) => DescentMissionDataV1.Remove(db, Mission);
    }
}
