using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentMalDysV1
    {
        private const uint Montefell = 820001, Kath = 820017, Soldier = 820018, Merrick = 510155, Fortuna = 510156;
        private const uint DeliveryFlag = 1464001, ToKath = 1, ToNorth = 2;
        private static readonly uint[] Armor = { 33749, 24364, 39876, 19693 };

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Kath, "Commander Kath", 9332, 510154, -256.2, 672.2, -296.6);
            db.Sql("INSERT INTO npc_package (id,package_id,comment) VALUES (820017,1456,'Commander Kath');");
            db.Sql(Sql.Creature(Soldier, "Thrax Soldier - Mal Dys", 20757, 46, 10406, 0, 53045, 53046));
            db.Sql(Sql.Stat(Soldier, 10406, 340));
            db.Sql(Sql.Pool(Soldier, 491.73, 470.33, 332.67, 2047, Soldier, 4, 4, 300, 4));
            Deliveries(db);
            Smiles(db);
            Encodings(db);
        }

        private static void Evidence(DescentMissionDataV1 m, uint id, string client, string estimate)
        {
            m.Evidence(1, MissionEvidenceSourceKind.Client, $"native:missionconversation/{id}", client);
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentMalDysV1",
                "ESTIMATE. Level 46. " + estimate, 0.3);
        }

        private static void Deliveries(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1464, "Special Deliveries", 13033, Montefell, null, 46);
            m.Prerequisite(1406);
            m.RadioCompletion();
            m.Reward(60000, 3450, Armor);
            var scene = AbyssObjectivesV1.Sequence(2047);
            scene.Supply(1464, "package", 97550);
            scene.HiddenObjectiveIds = new() { 2 };
            scene.Dialogue = new();
            m.Objective(1, 14146, 14147, 0, MissionObjectiveState.Incomplete, required: false);
            m.Objective(2, 14158, 14159, 1, MissionObjectiveState.Incomplete);
            m.Objective(3, 14152, 14153, 2, MissionObjectiveState.Incomplete, required: false);
            m.Indicator(1, 1, -256.2, 672.2, -296.6, 5);
            m.Indicator(3, 3, -285, 737.2, -649, 5);
            Officer(1, 1456, ToKath);
            Officer(3, 1782, ToNorth);
            m.Transition(2);
            m.ObjectiveState(2, 1, MissionObjectiveState.Completed);
            m.Transition(2, 2, 2);
            m.ObjectiveState(2, 2, 3, MissionObjectiveState.Completed);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1, transition: 2);
            Evidence(m, 1464, "13034-13036 package, Kath and North. 14148-14150 package 1456. 14164-14166 package 1782. 14158 has no description.",
                "After 1406. Kath model and placement. Armor as 1340. Either officer takes 97550. Second replies keep both options. Hidden delivery 2, flag 1464001, radio payout 60000 XP and 3450 credits.");
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Special_Deliveries",
                "General Montefell offers this mission. Retain the reachable seeded position from 1496.", 0.5);
            m.Enable(scene);

            void Officer(uint step, uint package, uint path)
            {
                m.Transition(step);
                m.Conversation(step, package);
                m.Action(step, 1, MissionActionKind.ConsumeMissionItem,
                    itemIntent: new ConsumeMissionItemIntent($"deliver-{step}", 1464, "package", 1, MissionItemScope.AssignmentIssued));
                m.Action(step, 2, MissionActionKind.SetPlayerFlag, playerFlag: DeliveryFlag, playerFlagValue: path);
                m.Transition(step, 2, 2, MissionObjectiveState.Incomplete);
                m.Conversation(step, package, 1, 2);
                // Close the other conversation once the delivery has been recorded.
                m.Transition(step, 3, 3);
                m.ObjectiveState(step, 3, 2, MissionObjectiveState.Completed);
                scene.Dialogue.Add(new MissionDialogueTopicDefinition(step, package, 1, MissionDialogueKind.Choice,
                    choices: new Dictionary<int, uint> { [1] = 1, [2] = 2 }));
            }
        }

        private static void Gate(DescentMissionDataV1 m, uint path)
        {
            m.Prerequisite(1464);
            m.FlagPrerequisite(DeliveryFlag, path, "Package delivered to " + (path == ToKath ? "Kath" : "North"), 2);
        }

        private static void Smiles(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1465, "Fortuna Smiles", 13038, Kath, Fortuna, 46);
            Gate(m, ToKath);
            m.Reward(60000, 3450, Armor);
            m.Objective(1, 14168, 14169, 0, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Conversation(1, 1460);
            m.Indicator(1, 1, 540.2, 471.72, 401.5, 5);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            Evidence(m, 1465, "13039-13041 find Fortuna Corman in Block AA-23. 14170 package 1460.",
                "Kath route, model and position near tower. Seeded Fortuna. Armor as 1340. 60000 XP and 3450 credits.");
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Fortuna_Smiles",
                "Kath gives this after Special Deliveries near -257, -295.", 0.5);
            m.Enable();
        }

        private static void Encodings(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1471, "Eloh Down and Dirty", 13072, Merrick, Merrick, 46);
            Gate(m, ToNorth);
            m.Reward(280000, 9400, new uint[] { 36359, 21120, 39876, 28654 });
            m.Objective(1, 14219, 14220, 0, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.ItemAcquired, 26470, 20);
            m.Indicator(1, 1, 491.73, 470.33, 332.67, 12);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            Evidence(m, 1471, "13073-13075 North and Montefell send the player to Merrick. 14219 soldiers, twenty genetic markers. MisDescentItemGeneticMarker 26470.",
                "Merrick after North delivery. Four Thrax using 531029 actions, guaranteed personal loot. Uncommon armor templates in the Descent band.");
            m.Evidence(3, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty",
                "Merrick gives and rewards. 280000 XP, 9400 credits, Reflective boots, Hazmat boots, Stealth legs or Motor Assist boots.", 0.5);
            m.Enable(new MissionSceneDefinition
            {
                ExistingFactObjectiveIds = new() { 1 },
                Items = new()
                {
                    new MissionItemBinding("encodings", 111208, MissionItemScope.CharacterOwned, 20,
                        MissionItemCleanupDisposition.Retain, MissionItemCleanupDisposition.Retain, MissionItemCleanupDisposition.Retain,
                        TurnInQuantity: 20, Drop: new MissionItemDropDefinition(new uint[] { Soldier }, 1, 2047, 100, 1))
                }
            });
        }

        public static void Down(MigrationBuilder db)
        {
            foreach (var id in new uint[] { 1471, 1465, 1464 })
                DescentMissionDataV1.Remove(db, id);
            db.Sql("DELETE FROM npc_package WHERE id=820017;");
            foreach (var table in new[] { "spawnpool", "creature_stat", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id BETWEEN 820017 AND 820018;");
        }
    }
}
