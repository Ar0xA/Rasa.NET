using System.Linq;
using Rasa.Data;
using Rasa.Packets.MapChannel.Server;
using Rasa.Structures;

namespace Rasa.Managers
{
    internal static class GrottoStalkers
    {
        private const uint Mission = 1771;

        internal static bool Reprogrammed(MapChannel map, Creature creature) =>
            map?.StalkersReprogrammed == true && creature.DbId == 820048 &&
            creature.SpawnPool?.DbId is 820048 or 820049;

        // A radio claim can retire the active journal before the next spawn tick.
        internal static void OnJournalApplied(MapChannel map, MissionLog current)
        {
            if (current.MissionId == Mission && current.State == MissionState.Active &&
                map?.MapInfo?.MapContextId == 1823 && map.IsSquadInstance &&
                current.Objectives.TryGetValue(5, out var console) && console.State == MissionObjectiveState.Completed)
                Update(map);
        }

        // Once the squad starts the encounter, leaving or abandoning does not reset
        // the valley. Only the targeting console (objective 5) changes allegiance.
        internal static void Update(MapChannel map)
        {
            if (map.StalkersReprogrammed)
                return;
            var active = false;
            var switched = false;
            foreach (var client in map.ClientList)
            {
                if (client.State != ClientState.Ingame || client.Player?.MapChannel != map ||
                    !client.Player.Missions.TryGetValue(Mission, out var mission) ||
                    mission.State != MissionState.Active)
                    continue;
                active = true;
                if (mission.Objectives.TryGetValue(5, out var console) && console.State == MissionObjectiveState.Completed)
                    switched = true;
            }
            if (!active)
                return;
            foreach (var pool in map.SpawnPools)
            {
                if (pool.DbId is not (820048 or 820049) || pool.Mode != SpawnPoolManager.ModeScripted || pool.Woken)
                    continue;
                pool.Woken = true;
                pool.UpdateTimer = pool.RespawnTime;
            }
            if (!switched)
                return;

            map.StalkersReprogrammed = true;
            foreach (var walker in map.MapCellInfo.Cells.Values.SelectMany(cell => cell.CreatureList)
                .Where(c => Reprogrammed(map, c) && c.State != CharacterState.Dying && c.State != CharacterState.Dead)
                .Distinct().ToArray())
            {
                walker.TargetCategory = TargetCategory.Friendly;
                walker.Hate.Clear();
                BehaviorManager.Instance.StopFighting(walker);
                CellManager.Instance.CellCallMethod(walker, new TargetCategoryPacket(TargetCategory.Friendly));
            }
        }
    }
}
