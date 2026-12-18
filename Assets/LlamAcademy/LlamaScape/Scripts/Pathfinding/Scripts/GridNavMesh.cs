using System;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Events;
using LlamAcademy.LlamaScape.Ticker;
using Unity.Collections;
using UnityEngine;
using Unity.Mathematics;
using Unity.Jobs;
using UnityEngine.Serialization;

namespace LlamAcademy.LlamaScape.Pathfinding
{
    [ExecuteInEditMode]
    [DefaultExecutionOrder(-1)]
    public class GridNavMesh : AbstractTickable
    {
        public int2 NumberOfCells = new(20, 20);
        public Dictionary<NavMeshLayer, GridNavMeshData> NavMeshData;
        public GridNavMeshData[] SerializedGridNavMeshData;
        [field: FormerlySerializedAs("Size")] [field: SerializeField] public float3 Size { get; private set; }= new(20, 2, 20);
        [field: FormerlySerializedAs("GroundCheckBoxSize")] [field: SerializeField, Range(0.001f, 1)] public float GroundCheckBoxSize
        {
            get;
            private set;
        } = .9f;

        [SerializeField] private TagsToLayerMap[] IgnoreTagsMap;
        [SerializeField] private LayerMask WalkableLayers = -1;
        [SerializeField] private int MaxPathLength = 100;

        private Dictionary<NavMeshLayer, NativeArray<GridNavMeshCell>> WalkableStateByLayer = new();
        private float2 CellSize;
        private Collider[] ColliderBuffer;
        private HashSet<IMoveable> TileBlockingMovables = new();
        private bool LastTickHadNoMoveables = false;

        private HashSet<int2> LastBlockedTiles = new();
        private HashSet<int2> CurrentBlockedTiles = new();
        private List<int2> NewBlockedTiles = new();

        private void OnEnable()
        {
            WalkableStateByLayer = new();
            int totalCells = NumberOfCells.x * NumberOfCells.y;
            WalkableStateByLayer.TryAdd(NavMeshLayer.AI, new NativeArray<GridNavMeshCell>(totalCells, Allocator.Persistent));
            WalkableStateByLayer.TryAdd(NavMeshLayer.Player, new NativeArray<GridNavMeshCell>(totalCells, Allocator.Persistent));
            WalkableStateByLayer.TryAdd(NavMeshLayer.LineOfSight, new NativeArray<GridNavMeshCell>(totalCells, Allocator.Persistent));

            NavMeshData = new();
            foreach (GridNavMeshData data in SerializedGridNavMeshData)
            {
                NavMeshData.TryAdd(data.Layer, data);
            }

            if (NavMeshData != null)
            {
                foreach (KeyValuePair<NavMeshLayer, GridNavMeshData> keyValuePair in NavMeshData)
                {
                    WalkableStateByLayer[keyValuePair.Key].CopyFrom(keyValuePair.Value.Values);
                    // PrintWalkableMatrix(WalkableState[keyValuePair.Key]);
                }
            }
            CellSize = new float2(Size.x, Size.z) / NumberOfCells;
            ColliderBuffer = new Collider[32];

            if (Application.isPlaying)
            {
                Bus<MoveableSpawnEvent>.OnEvent += HandleMoveableSpawn;
                Bus<MoveableDeathEvent>.OnEvent += HandleMoveableDeath;
                // GlobalGameTicker.Instance.RegisterTickable(this);
                LastTickHadNoMoveables = false;
            }
        }

        protected override void DoTick()
        {
            // previously I updated the NavMesh every tick to capture when units moved to 
            // prevent them from walking over one another, which is a mechanic in OSRS.
            // This was too laggy after the introduction of walls in the bake, so I need to sort out a new
            // scheme for that.
            return;
            // if (LastTickHadNoMoveables && TileBlockingMovables.Count == 0) return;
            //
            // // Reset to "baked" state - this is pretty inefficient
            // // AI is currently the only layer we care to update based on alive objects.
            // using NativeArray<GridNavMeshCell> state = CheckWalkableState(NavMeshLayer.AI);
            // state.CopyTo(NavMeshData[NavMeshLayer.AI].Values);
            // state.CopyTo(WalkableStateByLayer[NavMeshLayer.AI]);
            //
            // NewBlockedTiles.Clear();
            // CurrentBlockedTiles.Clear();
            //
            // // override current positions as not walkable for target units
            // foreach(IMoveable moveable in TileBlockingMovables)
            // {
            //     int2 position = GetCoordinates(moveable.WorldPosition);
            //     CurrentBlockedTiles.Add(position);
            //
            //     int index = GetIndex(position);
            //     NavMeshData[NavMeshLayer.AI].Values[index].isWalkable = false;
            //     NativeArray<GridNavMeshCell> cellMatrix = WalkableStateByLayer[NavMeshLayer.AI];
            //     var cell = cellMatrix[index];
            //     cell.isWalkable = false;
            //     cellMatrix[index] = cell;
            // }
            //
            // foreach (int2 tile in CurrentBlockedTiles)
            // {
            //     if (!LastBlockedTiles.Contains(tile))
            //     {
            //         NewBlockedTiles.Add(tile);
            //     }
            // }
            //
            // if (NewBlockedTiles.Count > 0)
            // {
            //     Bus<TilesInvalidatedEvent>.Raise(new TilesInvalidatedEvent(NewBlockedTiles, NavMeshLayer.AI));
            // }
            //
            // // Swap sets to avoid allocation - CurrentBlockedTiles becomes LastBlockedTiles for next tick
            // // C# tuple deconstruction magic
            // (LastBlockedTiles, CurrentBlockedTiles) = (CurrentBlockedTiles, LastBlockedTiles);
        }

        private void HandleMoveableDeath(MoveableDeathEvent evt)
        {
            TileBlockingMovables.Remove(evt.Moveable);
        }

        private void HandleMoveableSpawn(MoveableSpawnEvent evt)
        {
            if (evt.Moveable.IsTileBlocking)
            {
                TileBlockingMovables.Add(evt.Moveable);
            }
        }

        private void OnDisable()
        {
            foreach (KeyValuePair<NavMeshLayer, NativeArray<GridNavMeshCell>> keyValuePair in WalkableStateByLayer)
            {
                keyValuePair.Value.Dispose();
            }
            Bus<MoveableSpawnEvent>.OnEvent -= HandleMoveableSpawn;
            Bus<MoveableDeathEvent>.OnEvent -= HandleMoveableDeath;
        }

        public NativeArray<GridNavMeshCell> CheckWalkableState(NavMeshLayer layer, Allocator allocator = Allocator.Temp)
        {
            NativeArray<GridNavMeshCell> result = new(NumberOfCells.x * NumberOfCells.y, allocator);
            GatherWalkableState(layer, result);
            return result;
        }

        private void GatherWalkableState(NavMeshLayer layer, NativeArray<GridNavMeshCell> walkableState)
        {
            int2 coordinate;
            for (coordinate.x = 0; coordinate.x < NumberOfCells.x; ++coordinate.x)
            {
                for (coordinate.y = 0; coordinate.y < NumberOfCells.y; ++coordinate.y)
                {
                    walkableState[GetIndex(coordinate)] = CheckWalkable(coordinate, layer);
                }
            }

            for(coordinate.x = 0; coordinate.x < NumberOfCells.x; ++coordinate.x)
            {
                for (coordinate.y = 0; coordinate.y < NumberOfCells.y; ++coordinate.y)
                {
                    int index = GetIndex(coordinate);
                    GridNavMeshCell cell = walkableState[index];

                    int west  = GetIndex(coordinate + new int2(-1, 0));
                    int east  = GetIndex(coordinate + new int2( 1, 0));
                    int north = GetIndex(coordinate + new int2(0,  1));
                    int south = GetIndex(coordinate + new int2(0, -1));

                    // Adding inverted flags to cells because if I have a west wall, it is my west neighbor's east wall.
                    if(cell.flags.HasFlag(GridNavMeshCellFlags.WallWest) && west >= 0)
                    {
                        AddFlagToCell(walkableState, west, GridNavMeshCellFlags.WallEast);
                    }
                    if (cell.flags.HasFlag(GridNavMeshCellFlags.WallEast) && east >= 0)
                    {
                        AddFlagToCell(walkableState, east, GridNavMeshCellFlags.WallWest);
                    }
                    if (cell.flags.HasFlag(GridNavMeshCellFlags.WallNorth) && north >= 0)
                    {
                        AddFlagToCell(walkableState, north, GridNavMeshCellFlags.WallSouth);
                    }
                    if (cell.flags.HasFlag(GridNavMeshCellFlags.WallSouth) && south >= 0)
                    {
                        AddFlagToCell(walkableState, south, GridNavMeshCellFlags.WallNorth);
                    }
                }
            }
        }

        private void AddFlagToCell(NativeArray<GridNavMeshCell> walkableState, int index, GridNavMeshCellFlags flag)
        {
            var cell = walkableState[index];
            cell.flags |= flag;
            walkableState[index] = cell;
        }

        private void PrintWalkableMatrix(NativeArray<bool> walkableState)
        {
            int2 coordinate;
            System.Text.StringBuilder sb = new("[");
            for (coordinate.x = 0; coordinate.x < NumberOfCells.x; ++coordinate.x)
            {
                sb.Append("[");
                for (coordinate.y = 0; coordinate.y < NumberOfCells.y; ++coordinate.y)
                {
                    sb.Append(walkableState[GetIndex(coordinate)] ? 1 : 0).Append(", ");
                }

                sb.Append("]\n");
            }

            sb.Append("]");
            Debug.Log($"Walkable Matrix: \n{sb}");
        }

        public PathResult GetPath(int2 start, int2 end, NavMeshLayer layer, bool treatTargetAsUnreachable = false,
            Allocator allocator = Allocator.TempJob)
        {
            NativeArray<int2> path = new(MaxPathLength, allocator);
            NativeReference<int> pathLength = new(0, allocator);

            var job = new GetPathJob
            {
                start = start,
                end = end,
                path = path,
                cellMatrix = WalkableStateByLayer[layer],
                gridSize = NumberOfCells,
                pathLength = pathLength,
                treatTargetAsUnreachable = treatTargetAsUnreachable,
            };
            var handle = job.Schedule();

            return new PathResult
            {
                Handle = handle,
                Length = pathLength,
                Steps = path,
            };
        }

        public bool IsWalkable(Vector3 worldPosition, NavMeshLayer layer)
        {
            int2 coordinates = GetCoordinates(worldPosition);
            return IsWalkable(coordinates, layer);
        }

        public bool IsWalkable(int2 coordinates, NavMeshLayer layer)
        {
            int index = GetIndex(coordinates);
            return WalkableStateByLayer[layer][index].isWalkable;
        }

        public GridNavMeshCell GetCell(int2 coordinates, NavMeshLayer layer)
        {
            int index = GetIndex(coordinates);
            return WalkableStateByLayer[layer][index];
        }

        public void SetWalkable(Vector3 worldPosition, bool walkable, NavMeshLayer layer)
        {
            SetWalkable(GetCoordinates(worldPosition), walkable, layer);
        }

        public void SetWalkable(int2 coordinate, bool walkable, NavMeshLayer layer)
        {
            int index = GetIndex(coordinate);
            NativeArray<GridNavMeshCell> walkableLayer = WalkableStateByLayer[layer];
            GridNavMeshCell cell = walkableLayer[index];
            cell.isWalkable = walkable;
            walkableLayer[index] = cell;

            if (!walkable)
            {
                Bus<TilesInvalidatedEvent>.Raise(new TilesInvalidatedEvent(new[] { coordinate }, layer));
            }
        }

        public int2 GetCoordinates(Vector3 point)
        {
            float2 centered = new(point.x + Size.x / 2, point.z + Size.z / 2);
            float2 partial = centered / CellSize;
            int2 coordinates = (int2)math.floor(partial);
            return coordinates;
        }

        public Vector3 GetWorldPosition(int2 position)
        {
            return GetCellCenter(position);
        }

        public float3 GetCellCenter(int2 position)
        {
            float3 areaCenter = transform.position;
            float2 cellOffset = position * CellSize;
            cellOffset += CellSize / 2;
            float3 cellCenter = new(areaCenter.x + cellOffset.x - Size.x / 2, areaCenter.y,
                areaCenter.z + cellOffset.y - Size.z / 2);
            return cellCenter;
        }

        public int GetIndex(int2 coordinate)
        {
            if (coordinate.x < 0 || coordinate.y < 0 || coordinate.x >= NumberOfCells.x ||
                coordinate.y >= NumberOfCells.y)
            {
                return -1;
            }

            return coordinate.y * NumberOfCells.x + coordinate.x;
        }

        private GridNavMeshCell CheckWalkable(int2 coordinates, NavMeshLayer navMeshLayer)
        {
            float halfGroundCheckBoxSize = GroundCheckBoxSize / 2;
            var cellCenter = GetCellCenter(coordinates);
            var cellSize = new Vector3(halfGroundCheckBoxSize, Size.y / 2, halfGroundCheckBoxSize);

            TagsToLayerMap map = Array.Find(IgnoreTagsMap, (map) => map.Layer == navMeshLayer);
            bool isCenterBlocked = CheckForBlocker(cellCenter, cellSize, map) ?? true;

            if(isCenterBlocked) // Hit a blocked space. Don't need to consider walls or doors
            {
                return GridNavMeshCell.Unwalkable;
            }
            // Is walkable so we check for walls and pillars
            float wallThickness = (1 - GroundCheckBoxSize) / 2;
            float wallLength = 1 - 2 * wallThickness;
            float wallOffset = (1 - wallThickness) / 2;
            var verticalWallSize = new Vector3(wallThickness, Size.y, wallLength) / 2;
            var horizontalWallSize = new Vector3(wallLength, Size.y, wallThickness) / 2;

            bool hasSouthWall = CheckForBlocker(cellCenter + new float3(0, 0, -wallOffset), horizontalWallSize, map) ?? false;
            bool hasNorthWall = CheckForBlocker(cellCenter + new float3(0, 0,  wallOffset), horizontalWallSize, map) ?? false;
            bool hasEastWall  = CheckForBlocker(cellCenter + new float3( wallOffset, 0, 0), verticalWallSize, map) ?? false;
            bool hasWestWall  = CheckForBlocker(cellCenter + new float3(-wallOffset, 0, 0), verticalWallSize, map) ?? false;

            bool hasPillarNE = CheckForBlocker(cellCenter + new float3( wallOffset, 0,  wallOffset), horizontalWallSize, map) ?? false;
            bool hasPillarNW = CheckForBlocker(cellCenter + new float3(-wallOffset, 0,  wallOffset), horizontalWallSize, map) ?? false;
            bool hasPillarSE = CheckForBlocker(cellCenter + new float3( wallOffset, 0, -wallOffset), verticalWallSize, map) ?? false;
            bool hasPillarSW = CheckForBlocker(cellCenter + new float3(-wallOffset, 0, -wallOffset), verticalWallSize, map) ?? false;

            GridNavMeshCellFlags flags = GridNavMeshCellFlags.None;
            if (hasNorthWall)
            {
                flags |= GridNavMeshCellFlags.WallNorth;
            }
            if (hasEastWall)
            {
                flags |= GridNavMeshCellFlags.WallEast;
            }
            if (hasSouthWall)
            {
                flags |= GridNavMeshCellFlags.WallSouth;
            }
            if (hasWestWall)
            {
                flags |= GridNavMeshCellFlags.WallWest;
            }

            if (hasPillarNE)
            {
                flags |= GridNavMeshCellFlags.PillarNorthEast;
            }
            if (hasPillarNW)
            {
                flags |= GridNavMeshCellFlags.PillarNorthWest;
            }
            if (hasPillarSE)
            {
                flags |= GridNavMeshCellFlags.PillarSouthEast;
            }
            if (hasPillarSW)
            {
                flags |= GridNavMeshCellFlags.PillarSouthWest;
            }

            return new GridNavMeshCell(flags, true);
        }

        private bool? CheckForBlocker(Vector3 testCenter, Vector3 testSize, TagsToLayerMap map)
        {
            int hits = Physics.OverlapBoxNonAlloc(testCenter, testSize, ColliderBuffer);
            if (hits == 0) {
                return null; // Didn't hit anything, walkable or otherwise
            }
            bool hitBlocker = false;
            for (int i = 0; i < hits; ++i) {
                Collider hit = ColliderBuffer[i];
                ColliderBuffer[i] = null; // Protect against memory leak
                if (hitBlocker) {
                    // We already hit a blocker so we know it's not walkable. Just need to finish iterating to clear the colliderBuffer
                    continue;
                }

                int layer = hit.gameObject.layer;
                bool isWalkable = IsLayerInMask(layer, WalkableLayers); // Fancy code for "is layer in walkable layers"
                // if isWalkable = true, don't need to consider the ignore tags.
                if (!isWalkable && !IsIgnored(hit, map)) {
                    hitBlocker = true;
                }
            }
            return hitBlocker;
        }

        private bool IsIgnored(Collider hit, TagsToLayerMap map)
        {
            if(map == null)
            {
                return false;
            }
            // Ignore any object that matches configured tags
            foreach (string tag in map.IgnoreTags)
            {
                bool isIgnored = hit.CompareTag(tag);
                if (isIgnored)
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsLayerInMask(int layerNumber, LayerMask mask)
        {
            return (mask & (1 << layerNumber)) > 0;
        }

        [Serializable]
        private class TagsToLayerMap
        {
            public NavMeshLayer Layer;
            public string[] IgnoreTags;
        }

        public enum NavMeshLayer
        {
            AI,
            Player,
            LineOfSight
        }

        public struct PathResult
        {
            public NativeArray<int2> Steps;
            public NativeReference<int> Length;
            public JobHandle Handle;
            private bool IsDisposed;

            public bool IsValid => Handle.IsCompleted && Length.Value > 0;
            public bool IsComplete => Handle.IsCompleted;

            public void Dispose()
            {
                if (IsDisposed)
                {
                    return;
                }

                IsDisposed = true;
                if (Length.IsCreated)
                {
                    Length.Dispose();
                }

                if (Steps.IsCreated)
                {
                    Steps.Dispose();
                }
            }

            public void Complete()
            {
                Handle.Complete();
            }
        }
    }
}
