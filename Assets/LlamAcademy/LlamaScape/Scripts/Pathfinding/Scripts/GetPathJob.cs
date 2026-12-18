using Kurhan.Utils;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

using Debug = UnityEngine.Debug;

namespace LlamAcademy.LlamaScape.Pathfinding {
    public struct GetPathJob : IJob {

        [ReadOnly] public int2 gridSize;
        [ReadOnly] public NativeArray<GridNavMeshCell> cellMatrix;

        [ReadOnly] public int2 start;
        [ReadOnly] public int2 end;
        [ReadOnly] public bool treatTargetAsUnreachable;

        // Output array for the path
        public NativeArray<int2> path;
        // Output int for the number of nodes place in the path
        public NativeReference<int> pathLength;

        private static int2 TL = new(-1, 1);
        private static int2 TC = new(0, 1);
        private static int2 TR = new(1, 1);

        private static int2 CL = new(-1, 0);
        private static int2 CR = new(1, 0);

        private static int2 BL = new(-1, -1);
        private static int2 BC = new(0, -1);
        private static int2 BR = new(1, -1);

        private static readonly Neighbor[] offsets = new[] {
            new Neighbor{ position = CL, cost = 1 }, // 0
            new Neighbor{ position = CR, cost = 1 }, // 1
            new Neighbor{ position = BC, cost = 1 }, // 2
            new Neighbor{ position = TC, cost = 1 }, // 3
            // Below have dependencies indicated as a bitmask
            new Neighbor{ position = BL, cost = 1, dependencies = 0b0101 }, // 0, 2
            new Neighbor{ position = BR, cost = 1, dependencies = 0b0110 }, // 1, 2
            new Neighbor{ position = TL, cost = 1, dependencies = 0b1001 }, // 0, 3
            new Neighbor{ position = TR, cost = 1, dependencies = 0b1010 }, // 1, 3
        };

        // Separate array because changing the priority on the offsets array would break other cases
        // This priority list exactly matches the wiki for cardinal directions.
        private static readonly int2[] stopStandingOnTargetOffsets = new[] {
            CL, CR, BC, TC,
        };

        public void Execute() {
            if (!path.IsCreated || path.Length == 0) {
                pathLength.Value = -1;
                return;
            }

            // Handle standing on target
            if ((treatTargetAsUnreachable || !cellMatrix[GetIndex(start)].isWalkable) && math.all(start == end)) {
                for (int i = 0; i < stopStandingOnTargetOffsets.Length; ++i) {
                    var offset = stopStandingOnTargetOffsets[i];
                    int2 neighbor = start + offset;
                    int neighborIndex = GetIndex(neighbor);

                    if (CanTravel(start, offset) /*neighborIndex >= 0 && cellMatrix[neighborIndex]*/) {
                        path[0] = start;
                        path[1] = neighbor;
                        pathLength.Value = 2;
                        return;
                    }
                }
                //Debug.LogWarning($"Unable to find path from current position ({start.x}, {start.y}) where target is at same. No path on any cardinal direction.");
                path[0] = start;
                pathLength.Value = 1;
                return;
            }

            int totalCells = gridSize.x * gridSize.y;

            // Keeping names fScore and gScore as they are what are used in the wikipedia page for A-star algorithm
            // gScore is the cost to reach a particular node
            // fScore is the estimated cost to reach the exit from the node. The actual cost may be the fScore or higher
            // fScore is used to sort the to-visit nodes, so it is effective a measure of "how promising is this node".
            NativeArray<float> fScore = new(totalCells, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            NativeArray<float> gScore = new(totalCells, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            NativeArray<int2> cameFrom = new(totalCells, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            NativeArray<int> stepsToReach = new(totalCells, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            PriorityQueue<OpenTile> toVisit = new(1024, Comparer<OpenTile>.Create((OpenTile left, OpenTile right) => {
                int scoreComparison = left.fScore.CompareTo(right.fScore);
                if (scoreComparison != 0) {
                    return scoreComparison;
                }
                return left.enqueueOrder.CompareTo(right.enqueueOrder);
            }), Allocator.Temp);

            if(DoSearch(start, end, fScore, gScore, cameFrom, stepsToReach, toVisit, out int2 best)) {
                ReconstructPath(cameFrom, best, true);

                return;
            }
            // At this point, start -> end failed
            // Instead we should redo the search start -> best
            // We know we will not find a path, but we can still find a closest match
            DoSearch(start, best, fScore, gScore, cameFrom, stepsToReach, toVisit, out best); // Skip return value. It will be false.
            ReconstructPath(cameFrom, best, true);
        }

        private bool DoSearch(int2 src, int2 dest, NativeArray<float> fScore, NativeArray<float> gScore, NativeArray<int2> cameFrom, NativeArray<int> stepsToReach, PriorityQueue<OpenTile> toVisit, out int2 best) {
            int totalCells = gridSize.x * gridSize.y;
            toVisit.Clear();
            Clear(fScore);
            Clear(gScore);
            Clear(cameFrom);
            Clear(stepsToReach);

            int startIndex = GetIndex(src);
            gScore[startIndex] = 0;
            stepsToReach[startIndex] = 1; // Takes one slot in the path array
            fScore[startIndex] = Heuristic(src, dest);
            float bestScore = DistanceToTarget(src, dest);
            best = src;

            NativeArray<bool> visited = new(totalCells, Allocator.Temp);
            int enqueueCount = 0;
            toVisit.Enqueue(new OpenTile { position = src, fScore = fScore[startIndex], enqueueOrder = enqueueCount++ });

            while (toVisit.size > 0) {
                int2 current = toVisit.Dequeue().position;
                if (current.Equals(dest)) {
                    best = current;
                    return true;
                }
                int currentIndex = GetIndex(current);
                if (visited[currentIndex]) {
                    continue;
                }
                visited[currentIndex] = true;

                float currentDistance = DistanceToTarget(current, dest);
                if (currentDistance < bestScore) {
                    best = current;
                    bestScore = currentDistance;
                }

                int walkableMask = 0;
                //Debug.Log($"Visiting: ({current.x}, {current.y}) => {gScore[currentIndex]} :: {fScore[currentIndex]}");
                for (int i = 0; i < offsets.Length; ++i) {
                    var offset = offsets[i];
                    int2 neighbor = current + offset.position;
                    int neighborIndex = GetIndex(neighbor);
                    if (neighborIndex < 0) {
                        continue;
                    }

                    int currentSteps = stepsToReach[currentIndex];
                    int dependencies = offset.dependencies;
                    float cost = offset.cost;
                    if (dependencies == 0) {
                        // cost += currentSteps * 0.01f;
                    }
                    //Debug.Log($"Checking ({neighbor.x}, {neighbor.y}). Dep: {dependencies} :: Walkable: {walkableMask} :: Masked: {walkableMask & dependencies} :: Res: {(walkableMask & dependencies) == dependencies}");
                    // Check walkable mask to see if dependencies are met.
                    if ((walkableMask & dependencies) == dependencies && CanTravel(current, offset.position)) {
                        //Debug.Log($"Updating walkable mask: {walkableMask} -> {walkableMask | (1 << i)}");
                        walkableMask |= 1 << i; // turn on bit for this index saying we are walkable
                        float newGScore = gScore[currentIndex] + cost;
                        float oldGScore = gScore[neighborIndex];
                        if (newGScore < oldGScore) {
                            cameFrom[neighborIndex] = current;
                            gScore[neighborIndex] = newGScore;
                            fScore[neighborIndex] = newGScore + Heuristic(neighbor, dest);
                            int thisPathLength = stepsToReach[neighborIndex] = currentSteps + 1;
                            if (thisPathLength <= path.Length) {
                                if(treatTargetAsUnreachable && math.all(neighbor == end)) {
                                    //Debug.Log($"Skipping node ({neighbor.x}, {neighbor.y}) because treat unreachable and end is ({end.x}, {end.y})");
                                } else {
                                    toVisit.Enqueue(new OpenTile { position = neighbor, fScore = fScore[neighborIndex], enqueueOrder = enqueueCount++ });
                                }
                            }
                        }
                    }
                }
                //Debug.Log($"End loop");
            }
            return false;
        }

        private bool CanTravel(int2 position, int2 offset)
        {

            int index = GetIndex(position);
            int offsetIndex = GetIndex(position + offset);
            if(index < 0 || offsetIndex < 0)
            {
                return false;
            }
            GridNavMeshCell cell = cellMatrix[index];
            GridNavMeshCell offsetCell = cellMatrix[offsetIndex];
            //UnityEngine.Debug.Log($"Checking from [{position.x}, {position.y}] going [{offset.x}, {offset.y}]. TargetWalkable: {offsetCell.isWalkable}. Wall Flag Check: {walls} My Walls: {cell.flags}. Walls Valid?: {(cell.flags & walls) == GridNavMeshCellFlags.None}");

            int2 absOffset = math.abs(offset);
            int offsetDistance = absOffset.x + absOffset.y;

            if(offsetDistance == 1)
            {
                GridNavMeshCellFlags walls = GetWallFlags(offset);
                bool noWallsBlocking = (cell.flags & walls) == GridNavMeshCellFlags.None;
                // UnityEngine.Debug.Log($"Can Travel from ({position.x}, {position.y}) by ({offset.x}, {offset.y}): {offsetCell.isWalkable && noWallsBlocking} :: {offsetCell.isWalkable} && {noWallsBlocking} :: {index} : {offsetIndex}");
                return offsetCell.isWalkable && noWallsBlocking;
            }
            else if(offsetDistance == 2)
            {
                int2 xOffset = new(offset.x, 0);
                int2 yOffset = new(0, offset.y);

                GridNavMeshCellFlags myPillar = GetPillar(offset);
                GridNavMeshCellFlags offsetPillar = GetPillar(-offset);

                return CanTravel(position, yOffset)
                    && CanTravel(position + yOffset, xOffset)
                    && CanTravel(position, xOffset)
                    && CanTravel(position + xOffset, yOffset)
                    && (cell.flags & myPillar) == GridNavMeshCellFlags.None
                    && (offsetCell.flags & offsetPillar) == GridNavMeshCellFlags.None;
            }
            return false;
        }

        private GridNavMeshCellFlags GetPillar(int2 offset) {
            if (offset.x == 1 && offset.y == 1) {
                return GridNavMeshCellFlags.PillarNorthEast;
            }
            if (offset.x == -1 && offset.y == 1) {
                return GridNavMeshCellFlags.PillarNorthWest;
            }
            if (offset.x == 1 && offset.y == -1) {
                return GridNavMeshCellFlags.PillarSouthEast;
            }
            if (offset.x == -1 && offset.y == -1) {
                return GridNavMeshCellFlags.PillarSouthWest;
            }
            return GridNavMeshCellFlags.None;
        }

        private GridNavMeshCellFlags GetWallFlags(int2 offset)
        {
            GridNavMeshCellFlags flags = GridNavMeshCellFlags.None;
            if(offset.x == -1)
            {
                flags |= GridNavMeshCellFlags.WallWest;
            }
            if (offset.x == 1)
            {
                flags |= GridNavMeshCellFlags.WallEast;
            }
            if (offset.y == -1)
            {
                flags |= GridNavMeshCellFlags.WallSouth;
            }
            if (offset.y == 1)
            {
                flags |= GridNavMeshCellFlags.WallNorth;
            }
            return flags;
        }

        private void Clear(NativeArray<int> stepsToReach) {
            for (int i = 0; i < stepsToReach.Length; ++i) {
                stepsToReach[i] = int.MaxValue;
            }
        }

        private void Clear(NativeArray<int2> cameFrom) {
            int2 cleared = new(-1, -1); // Can never have come from negative indices
            for (int i = 0; i < cameFrom.Length; ++i) {
                cameFrom[i] = cleared;
            }
        }

        private void Clear(NativeArray<float> array) {
            for (int i = 0; i < array.Length; ++i) {
                array[i] = float.PositiveInfinity; // gScore and fScore default to infinity
            }
        }

        private int GetIndex(int2 coordinate) {
            if (coordinate.x < 0 || coordinate.y < 0 || coordinate.x >= gridSize.x || coordinate.y >= gridSize.y) {
                return -1;
            }
            return coordinate.y * gridSize.x + coordinate.x;
        }

        private void ReconstructPath(NativeArray<int2> cameFrom, int2 current, bool reverse) {
            int index = 0;
            do {
                path[index] = current;
                index += 1;
            } while (index < path.Length && (current = cameFrom[GetIndex(current)]).x >= 0);
            pathLength.Value = index;

            if(reverse) {
                int pivot = index / 2;
                int lenMinusOne = index - 1;
                for (int i = 0; i < pivot; ++i) {
                    (path[i], path[lenMinusOne - i]) = (path[lenMinusOne - i], path[i]);
                }
            }
        }

        /// <summary>
        /// Estimated steps from <paramref name="position"/> to <paramref name="target"/>.
        /// The Chebyshev distance is exact on open ground because a diagonal step costs one tick, the same as a cardinal step.
        /// Zeroing it makes the search expand Tiles in the same order as OSRS's breadth-first search, so Paths match OSRS exactly.
        /// </summary>
        private float Heuristic(int2 position, int2 target) {
            float heuristic = math.cmax(math.abs(target - position));
            heuristic = 0;
            return heuristic;
        }

        /// <summary>
        /// Straight-line distance used by best-effort navigation to pick the closest reachable Tile when the target cannot be reached.
        /// </summary>
        private float DistanceToTarget(int2 position, int2 target) {
            return math.length(target - position);
        }

        private struct Neighbor {
            public int2 position;
            public float cost;
            public int dependencies;
        }

        /// <summary>
        /// A Tile waiting to be visited. Ties on <see cref="fScore"/> are broken by <see cref="enqueueOrder"/>
        /// so that equally good Tiles are visited first-in-first-out, matching the OSRS neighbor order.
        /// </summary>
        private struct OpenTile {
            public int2 position;
            public float fScore;
            public int enqueueOrder;
        }
    }
}
