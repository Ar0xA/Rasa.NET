using System;
using System.Collections.Generic;
using System.Numerics;
using Rasa.Data;
using Rasa.Structures;

namespace Rasa.Managers
{
    // One puzzle per running Sanctus Grotto copy. Objective 4 opens the hidden
    // path independently of objective 5, which changes Stalker allegiance.
    internal sealed class GrottoTemple
    {
        internal const uint PedestalClass = 10202;
        internal enum Input { Ignored, Correct, Wrong, Solved }
        internal sealed record Pedestal(uint SignClass, Vector3 Position);

        // TaRapedia solution order. The client places Function opposite Not
        // and Through opposite Control. Origins are projected to the bridge floor.
        internal static readonly IReadOnlyList<Pedestal> Solution =
            Array.AsReadOnly(new Pedestal[]
            {
                new(28419, new(125.3f, 166.43f, -278.6f)), // Neph
                new(28420, new(133.5f, 166.43f, -294.4f)), // Function
                new(28421, new(117.6f, 166.43f, -294.5f)), // Through
                new(28422, new(117.7f, 166.43f, -278.7f)), // Control
                new(28423, new(133.4f, 166.43f, -278.2f)), // Not
                new(28424, new(125.3f, 166.43f, -294.6f)), // Choice
            });

        internal static readonly Vector3 FieldAt = new(-6, 173, -48);
        internal static readonly Vector3 DoorAt = new(184.3f, 177.1f, -286.1f);
        internal const float GateYaw = -MathF.PI / 2;

        internal static void PlaceGates(MapChannel map)
        {
            if (!map.IsSquadInstance || map.MapInfo.MapContextId != 1823)
                return;
            map.StatueField ??= Place("banemajor", FieldAt);
            map.CavernDoor ??= Place("grotto", DoorAt);

            ForceFields.Field Place(string key, Vector3 position)
            {
                var field = ForceFields.Place(map, ForceFields.ClassOf(key), ForceFields.Side.B, position, GateYaw, 1);
                field.Sealed = true;
                return field;
            }
        }

        private readonly MapChannel _map;

        private GrottoTemple(MapChannel map)
        {
            _map = map;
            Open(map.StatueField);
        }

        private static void Open(ForceFields.Field gate)
        {
            if (gate is { IsDestroyed: false })
                ForceFields.Damage(gate, gate.Health, 0);
        }

        // A member who has already turned in 1771 cannot repeat the controls
        // in a new copy. Restore access without changing its Stalker allegiance.
        internal static void CatchUp(MapChannel map)
        {
            if (map.Temple != null || map.MapInfo.MapContextId != 1823 || !map.IsSquadInstance)
                return;
            foreach (var client in map.ClientList)
            {
                if (client.State != ClientState.Ingame || client.Player?.MapChannel != map)
                    continue;
                var player = client.Player;
                if (player.MissionHistory.TryGetValue(1771, out var state) &&
                    state is MissionState.Completed or MissionState.Success)
                {
                    map.Temple = new GrottoTemple(map);
                    return;
                }
                if (player.Missions.TryGetValue(1771, out var log))
                    ApplyShutdown(map, log);
                if (map.Temple != null)
                    return;
            }
        }

        internal static void ApplyShutdown(MapChannel map, MissionLog mission)
        {
            if (map?.MapInfo?.MapContextId == 1823 && map.IsSquadInstance &&
                mission.MissionId == 1771 && mission.State == MissionState.Active &&
                mission.Objectives.TryGetValue(4, out var field) && field.State == MissionObjectiveState.Completed)
                map.Temple ??= new GrottoTemple(map);
        }

        internal int Progress { get; private set; }
        internal bool Solved => Progress == Solution.Count;

        // Only accept a server-resolved pedestal. Repeated use of an already
        // lit pedestal is harmless, including a squad mate's simultaneous click.
        internal Input Press(uint signClass)
        {
            if (Solved)
                return Input.Ignored;
            for (var index = Progress; index < Solution.Count; index++)
            {
                if (Solution[index].SignClass != signClass)
                    continue;
                if (index != Progress)
                {
                    Progress = 0;
                    return Input.Wrong;
                }
                Progress++;
                if (!Solved)
                    return Input.Correct;
                Open(_map.CavernDoor);
                return Input.Solved;
            }
            return Input.Ignored;
        }
    }
}
