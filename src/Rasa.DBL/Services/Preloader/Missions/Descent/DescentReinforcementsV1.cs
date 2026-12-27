using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    using Abyss;

    public static class DescentReinforcementsV1
    {
        private const uint Mission = 1461, Maddox = 820024, Shaw = 820032, Richardson = 820033;
        private const uint Infantry = 820034, Shotgunner = 820035;

        public static void Up(MigrationBuilder db)
        {
            DescentFortVirgilV1.Contact(db, Shaw, "Captain Shaw", 9666, 510153, -170, 440.72, -113.2);
            DescentFortVirgilV1.Contact(db, Richardson, "Corporal Richardson", 9668, 510159, 26.9251, 443.13, -299.1158);
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820032,1753,'Captain Shaw');");

            // Only the two contacts have public pools. Each escort is local to one assignment.
            void Soldier(uint id, uint name, uint model)
            {
                db.Sql($"INSERT INTO creature (id,comment,class_id,faction,level,max_hp,name_id,run_speed,walk_speed,action1,action2,action3,action4,action5,action6,action7,action8) " +
                    $"SELECT {id},'Inferno reinforcement - Descent',class_id,faction,level,max_hp,{name},9,5,0,0,0,0,0,0,0,0 FROM creature WHERE id={model};");
                db.Sql($"INSERT INTO creature_appearance (id,slot_id,class_id,color) SELECT {id},slot_id,class_id,color FROM creature_appearance WHERE id={model};");
            }
            Soldier(Infantry, 8716, 510159);
            Soldier(Shotgunner, 8718, 510157);

            var m = new DescentMissionDataV1(db, Mission, "Raging Inferno", 13010, Maddox, Richardson, 46);
            m.Reward(130000, 6900, new uint[] { 123167, 123202, 123177, 123182 });
            m.Objective(3, 13018, 13019, 0, MissionObjectiveState.Incomplete);
            m.Objective(5, 17597, 17598, 1, MissionObjectiveState.Inactive);
            m.Objective(6, 17599, 17600, 2, MissionObjectiveState.Inactive);
            m.Objective(2, 13021, 13022, 3, MissionObjectiveState.Inactive);
            foreach (var step in new uint[] { 3, 5, 6, 2 })
                m.Transition(step);
            m.Conversation(3, 1753);
            m.Indicator(3, 3, -170, 440.72, -113.2);
            m.Area(2, 2047, 26.9251, 443.13, -299.1158, 6);
            m.EnterArea(2, 2);
            m.FailOnDeadline(2, 600, transition: 2);
            m.Indicator(2, 2, 26.9251, 443.13, -299.1158, 6);
            void Next(uint from, uint to)
            {
                m.Action(from, 1, MissionActionKind.RevealObjective, targetObjective: to);
                m.Action(from, 2, MissionActionKind.ActivateObjective, targetObjective: to, state: MissionObjectiveState.Incomplete);
            }
            Next(3, 5);
            m.ObjectiveState(5, 3, MissionObjectiveState.Completed);
            Next(5, 6);
            m.ObjectiveState(6, 5, MissionObjectiveState.Completed);
            Next(6, 2);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);

            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.HiddenObjectiveIds = new() { 5, 6 };
            m.Scenario(21, "Shaw splits the unit", 0);
            m.Action(6, 3, MissionActionKind.StartScenario, scenario: 21);
            m.Scenario(22, "Reinforcements leave the escort", 0);
            m.Action(2, 2, MissionActionKind.StartScenario, scenario: 22);
            // Both the deadline and abandonment take the timed failure transition.
            m.Action(2, 1, MissionActionKind.StartScenario, scenario: 22, transition: 2);
            scene.Sequences[21] = new SceneSequenceDefinition();
            scene.Sequences[22] = new SceneSequenceDefinition();
            void Escort(string role, uint template, ScenePosition at)
            {
                scene.Actors.Add(role, new SceneActorDefinition(role, SceneActorKind.Creature, template, at,
                    GameplayPolicy: new ActorGameplayPolicy { Invulnerable = true }, OwnerOnly: true));
                scene.Sequences[21].World.Add(new EnsureActorIntent($"spawn-{role}", role));
                scene.Sequences[21].World.Add(new FollowActorIntent($"follow-{role}", role, 0));
                scene.Sequences[22].World.Add(new RemoveActorIntent($"deliver-{role}", role));
            }
            Escort("infantry", Infantry, new(-169, 440.72f, -114.2f));
            Escort("shotgunner", Shotgunner, new(-168, 440.72f, -115.2f));
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1461",
                "13010-13014, 13018-13022. Shaw 9666 package 1753 sends part of his unit to Richardson 9668. Placeholder objectives 5 and 6.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Raging_Inferno",
                "Maddox at Antaeus Hollow. Level 46. Ten minutes from Shaw. Richardson pays 130000 XP, 6900 credits and a resistance debuff module.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentReinforcementsV1",
                "ESTIMATE. Independent offer. Placement, models, two personal invulnerable followers, hidden split stages, six metre arrival. Grade 5 modules.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("DELETE FROM npc_package WHERE id=820032;");
            db.Sql("DELETE FROM spawnpool WHERE id BETWEEN 820032 AND 820033;");
            db.Sql("DELETE FROM creature_appearance WHERE id BETWEEN 820032 AND 820035;");
            db.Sql("DELETE FROM creature WHERE id BETWEEN 820032 AND 820035;");
        }
    }
}
