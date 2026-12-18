using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;

namespace LlamAcademy.LlamaScape.Pathfinding {
    public class GridNavMeshData : ScriptableObject
    {
        public GridNavMesh.NavMeshLayer Layer;
        [FormerlySerializedAs("numberOfCells")] public int2 NumberOfCells;
        public GridNavMeshCell[] Values;
    }

    [Serializable]
    public struct GridNavMeshCell {
        public GridNavMeshCellFlags flags;
        public bool isWalkable;

        public GridNavMeshCell(GridNavMeshCellFlags flags, bool isWalkable) {
            this.isWalkable = isWalkable;
            this.flags = flags;
        }

        public static GridNavMeshCell Unwalkable => new(GridNavMeshCellFlags.None, false);
    }

    [Flags]
    public enum GridNavMeshCellFlags : byte {
        None = 0,
        WallNorth = 1,
        WallSouth = 2,
        WallEast = 4,
        WallWest = 8,
        PillarNorthEast= 16,
        PillarNorthWest = 32,
        PillarSouthEast = 64,
        PillarSouthWest = 128,
    }
}
