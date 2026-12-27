using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentDobeckV1
    {
        private const uint Dobeck = 820021, Crowley = 510158, ArmorDecision = 1470001;

        public static void Up(MigrationBuilder db)
        {
            // Like Norton on Plateau, a prone human keeps the NPC conversation channel.
            DescentFortVirgilV1.Contact(db, Dobeck, "Corporal Max Dobeck", 9690, 510153, 109, 253.8, 445);
            db.Sql("INSERT INTO spawnpool_pose (id, pose) VALUES (820021, 7);");

            var m = new DescentMissionDataV1(db, 1470, "Take it or Leave it", 13067, Dobeck, Crowley, 46);
            m.Reward(60000, 3450, new uint[] { 33749, 24364, 39876, 19693 });
            m.Objective(1, 13229, 13230, 0, MissionObjectiveState.Incomplete);
            m.Indicator(1, 1, 128.1, 382.6, 588.1, 5);
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.Dialogue = new()
            {
                new MissionDialogueTopicDefinition(1, 1777, 1, MissionDialogueKind.Choice,
                    choices: new Dictionary<int, uint> { [1] = 1, [2] = 2 })
            };
            // 13232 returns the armor. 13233 reports only the note. Both deliver the news.
            foreach (uint reply in new uint[] { 1, 2 })
            {
                m.Transition(1, reply, reply);
                m.Conversation(1, 1777, 1, reply);
                m.Action(1, 1, MissionActionKind.SetPlayerFlag, playerFlag: ArmorDecision, playerFlagValue: reply, transition: reply);
                m.Action(1, 2, MissionActionKind.GrantReward, reward: 1, transition: reply);
            }
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1470",
                "13067-13071 corpse and PDA. Objective 13229/13230, package 1777 flag 1, replies 13232/13233. Names 9690 and 9691.");
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentDobeckV1",
                "ESTIMATE. Dobeck as a prone 3846 contact modeled on North at (109,253.8,445) by the Drill. No prerequisite. Level 46 and 60000 XP, 3450 credits and armor choices as 1465. Flag 1470001 records the reply without issuing equipment.", 0.3);
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Seismic_Situation",
                "Return to the area where Take it or Leave it began to enter the Bane tunnels.", 0.5);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, 1470);
            db.Sql("DELETE FROM spawnpool_pose WHERE id=820021;");
            db.Sql("DELETE FROM creature_appearance WHERE id=820021;");
            db.Sql("DELETE FROM spawnpool WHERE id=820021;");
            db.Sql("DELETE FROM creature WHERE id=820021;");
        }
    }
}
