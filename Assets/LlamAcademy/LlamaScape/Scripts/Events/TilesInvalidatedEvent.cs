using System.Collections.Generic;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Pathfinding;
using Unity.Mathematics;

namespace LlamAcademy.LlamaScape.Events
{
    public readonly struct TilesInvalidatedEvent : IEvent
    {
        public IReadOnlyList<int2> UnwalkableTiles { get; }
        public GridNavMesh.NavMeshLayer Layer { get; }

        public TilesInvalidatedEvent(IReadOnlyList<int2> unwalkableTiles, GridNavMesh.NavMeshLayer layer)
        {
            UnwalkableTiles = unwalkableTiles;
            Layer = layer;
        }
    }
}
