using LlamAcademy.LlamaScape.Pathfinding;
using Unity.Mathematics;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Utils
{
    public static class LineOfSightChecker
    {
        /// <summary>
        /// Checks if there is a clear line of sight between two grid coordinates on the LineOfSight layer.
        /// Uses DDA (Digital Differential Analyzer) algorithm to traverse the grid.
        /// </summary>
        public static bool HasLineOfSight(GridNavMesh navMesh, int2 start, int2 end, out int distance)
        {
            distance = 0;
            if (start.Equals(end)) return true;

            int dx = end.x - start.x;
            int dy = end.y - start.y;

            int steps = math.max(math.abs(dx), math.abs(dy));
            distance = steps;

            float xInc = (float)dx / steps;
            float yInc = (float)dy / steps;

            float x = start.x;
            float y = start.y;

            for (int i = 1; i <= steps; i++)
            {
                x += xInc;
                y += yInc;

                int2 currentTile = new int2(Mathf.RoundToInt(x), Mathf.RoundToInt(y));

                if (!navMesh.IsWalkable(currentTile, GridNavMesh.NavMeshLayer.LineOfSight))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
