using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentRaceV1
    {
        private const uint Mission = 1552, Hatch = 820043, Ezekiel = 820044, Refuge = 2156;

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Ezekiel, "Ezekiel", 9749, 790653, -18, 11.03, 60);
            db.Sql("UPDATE spawnpool SET map_context_id=2156 WHERE id=820044;");
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820044,1940,'Ezekiel');");

            var m = new DescentMissionDataV1(db, Mission, "Race to the Finish", 14086, Hatch, Ezekiel, 45);
            m.Reward(0, 9600, new uint[] { 123277, 123162, 123262, 123002 });
            m.Objective(1, 14204, 14205, 0, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Conversation(1, 1940);
            m.Indicator(1, 1, -18, 11.03, 60, 5, Refuge);
            m.FailOnDeadline(1, 1800, transition: 2);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);

            var scene = new MissionSceneDefinition
            {
                Script = "data.sequence",
                MapContextId = Refuge,
                BoundMapContextId = Refuge,
                Requirement = new AnyRequirement(new MissionRequirement[]
                {
                    new MissionStateRequirement(1553, MissionState.Completed),
                    new MissionStateRequirement(1558, MissionState.Completed)
                })
            };
            // Hatch accompanies this player. Only the conversation with Ezekiel ends the race.
            scene.Actors["hatch"] = new SceneActorDefinition("hatch", SceneActorKind.Creature, Hatch,
                new(-185, 1.555f, 136), GameplayPolicy: new ActorGameplayPolicy { Invulnerable = true },
                OwnerOnly: true, ReplacesPublicSpawnId: Hatch, ReplaceWhilePresent: true);
            scene.Sequences[0] = new SceneSequenceDefinition
            {
                World = { new EnsureActorIntent("bring-hatch", "hatch"), new FollowActorIntent("follow", "hatch", 0) }
            };
            m.Scenario(1, "Hatch leaves the escort", 0);
            scene.Sequences[1] = new SceneSequenceDefinition
            {
                World = { new RemoveActorIntent("release-hatch", "hatch") }
            };
            m.Action(1, 2, MissionActionKind.StartScenario, scenario: 1);
            m.Action(1, 1, MissionActionKind.StartScenario, scenario: 1, transition: 2);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1552",
                "14086-14090, 14204-14206. Proceed with Hatch before drill reactivation. Objective conversation 1940 flag 1. Ezekiel 9749.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Race_to_the_Finish",
                "Hatch to Ezekiel after Into the Refuge, 30 minutes, XP None, 9600 credits. Four recipes for power steal, critical hits, adrenaline steal and health regeneration.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/",
                "Level 45 and reward 9600.", 0.5);
            m.Evidence(4, MissionEvidenceSourceKind.Reconstruction, "repository:DescentRaceV1",
                "ESTIMATE. Either branch, deadline from acceptance, personal invulnerable Hatch and shared drill stopped during local races. Zuriel model and placement, 5 m radius. One grade 5 effect module in place of unavailable recipes.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            foreach (var table in new[] { "npc_package", "spawnpool", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id={Ezekiel};");
        }
    }
}
