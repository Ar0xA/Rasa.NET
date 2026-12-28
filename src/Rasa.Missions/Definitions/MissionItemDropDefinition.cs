using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Rasa.Missions.Definitions
{
    public sealed class MissionItemDropDefinition
    {
        [JsonInclude, JsonRequired] public IReadOnlyList<uint> CreatureIds { get; private init; }
        [JsonInclude, JsonRequired] public uint ObjectiveId { get; private init; }
        [JsonInclude, JsonRequired] public uint MapContextId { get; private init; }
        [JsonInclude, JsonRequired] public int ChancePercent { get; private init; }
        [JsonInclude, JsonRequired] public uint Quantity { get; private init; }

        /// <summary>When present, only these source pools qualify on the specified map.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<uint> SpawnPoolIds { get; }

        public bool AllowsPool(uint poolId) => SpawnPoolIds == null || SpawnPoolIds.Contains(poolId);

        [JsonConstructor]
        public MissionItemDropDefinition(IReadOnlyList<uint> creatureIds, uint objectiveId,
            uint mapContextId, int chancePercent, uint quantity, IReadOnlyList<uint> spawnPoolIds = null)
        {
            if (creatureIds == null || creatureIds.Count == 0 ||
                creatureIds.Any(id => id == 0) || creatureIds.Distinct().Count() != creatureIds.Count ||
                mapContextId == 0 || chancePercent < 0 || chancePercent > 100 || quantity == 0)
                throw new ArgumentException("Invalid mission item drop source, map, chance or quantity.");
            if (spawnPoolIds != null && (spawnPoolIds.Count == 0 || spawnPoolIds.Contains(0U) ||
                spawnPoolIds.Distinct().Count() != spawnPoolIds.Count))
                throw new ArgumentException("Expected distinct nonzero source pools.", nameof(spawnPoolIds));
            SpawnPoolIds = spawnPoolIds == null ? null : Array.AsReadOnly(spawnPoolIds.ToArray());
            CreatureIds = Array.AsReadOnly(creatureIds.ToArray());
            ObjectiveId = objectiveId;
            MapContextId = mapContextId;
            ChancePercent = chancePercent;
            Quantity = quantity;
        }
    }
}
