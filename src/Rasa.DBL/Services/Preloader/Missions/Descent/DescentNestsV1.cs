using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Structures.World;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentNestsV1
    {
        private const uint Mission = 1773, Grotto = 1823;

        public static void Up(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, Mission, "Nothing But Nests", 17668, null, null, 50);
            // The first steps off either landing also advance Baneful Excavations.
            m.Area(10, Grotto, 60, 145, -130, 4.5, 3);
            m.Area(11, Grotto, 59, 145, -81, 4.5, 3);
            m.RadioOfferAndCompletion(new(MissionOfferSourceKind.ServerEvent, "area.enter:10", Grotto),
                new(MissionOfferSourceKind.ServerEvent, "area.enter:11", Grotto));
            m.Reward(150000, 10000, new uint[] { 120575, 120576, 120577, 120578 });

            // Preserve the walkthrough order without losing a squad's early queen kill.
            m.Objective(3, 18062, 18063, 0, MissionObjectiveState.Incomplete, 18064);
            m.Objective(1, 17718, 17719, 1, MissionObjectiveState.Incomplete);
            m.Objective(2, 17720, 17721, 2, MissionObjectiveState.Incomplete);
            foreach (var objective in new uint[] { 3, 1, 2 })
            {
                m.Transition(objective);
                m.Action(objective, 1, MissionActionKind.GrantReward, reward: 1);
            }

            m.Scenario(1, "Distinct Sanctus hives", 12);
            for (uint site = 1; site <= 12; site++)
                m.Progress(3, MissionProgressEventKind.ScenarioEvent, site, 10, counter: 1, trigger: site);

            m.Area(1, Grotto, -78, 113.6, -189, 16, 5);
            m.EnterArea(1, 1);
            m.Indicator(1, 1, -78, 113.6, -189, 16, Grotto);
            m.Progress(2, MissionProgressEventKind.CreatureKilled, 820052, null);
            m.Indicator(2, 1, -78, 113.6, -189, 5, Grotto);

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1773",
                "17668-17672, 17718-17721 and 18062-18064. Ten hives, find the nest and kill the queen. Sanctus names 10166 and 10167.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto",
                "Radio after the drop, spare nests, queen, 10000 credits and one blue healing tool, filament blade, pulse staff or sonic pistol.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentNestsV1",
                "ESTIMATE. Level 50, Excavations XP, choices 120575-120578, both lower offers, parallel objectives, ten distinct sites among twelve, queen-only kill credit and lair markers.", 0.3);
            m.Enable(Abyss.AbyssObjectivesV1.Sequence(Grotto));
        }

        public static void Down(MigrationBuilder db) => DescentMissionDataV1.Remove(db, Mission);
    }
}
