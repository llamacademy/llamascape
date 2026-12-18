using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Pathfinding.Editor
{
    [CustomEditor(typeof(GridNavMesh))]
    public class GridNavMeshEditor : UnityEditor.Editor
    {
        private static readonly Color WallColor = new Color(1f, 0.5f, 0f);

        private GUIStyle CoordinateLabelStyle;
        private GridNavMesh.NavMeshLayer SelectedLayer;
        private bool EnableDebugView;

        private void OnEnable()
        {
            CoordinateLabelStyle = new GUIStyle()
            {
                normal = new GUIStyleState()
                {
                    textColor = Color.white
                },
                fontSize = 10
            };
        }

        public void OnSceneGUI()
        {
            if (!EnableDebugView || target == null || target is not GridNavMesh grid ||
                grid.NavMeshData == null) return;

            Camera camera = SceneView.currentDrawingSceneView.camera;
            if (camera == null) return;

            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
            Vector3 gridPosition = grid.transform.position;
            Vector3 gridSize = grid.Size;
            int2 numberOfCells = grid.NumberOfCells;
            float2 cellSize = new float2(gridSize.x, gridSize.z) / numberOfCells;
            float checkBoxSize = grid.GroundCheckBoxSize;
            Vector3 cubeSize = new Vector3(checkBoxSize, gridSize.y, checkBoxSize);
            Vector3 extents = cubeSize * 0.5f;
            int totalCells = numberOfCells.x * numberOfCells.y;

            Handles.DrawWireCube(gridPosition, gridSize);

            List<Vector3> walkablePoints = new List<Vector3>();
            List<Vector3> blockedPoints = new List<Vector3>();
            List<Vector3> wallPoints = new List<Vector3>();

            // big performance gain from parallel.for + using draw lines instead of Handles.DrawWireCube for each grid location.
            Parallel.For(0, totalCells,
                () => (walkable: new List<Vector3>(), blocked: new List<Vector3>(), wall: new List<Vector3>()),
                (i, _, localLists) =>
                {
                    int x = i % numberOfCells.x;
                    int y = i / numberOfCells.x;

                    float2 cellOffset = new float2(x, y) * cellSize + cellSize / 2f;
                    Vector3 cellCenter = new Vector3(
                        gridPosition.x + cellOffset.x - gridSize.x / 2f,
                        gridPosition.y,
                        gridPosition.z + cellOffset.y - gridSize.z / 2f
                    );

                    if (IsVisible(planes, cellCenter, extents))
                    {
                        GridNavMeshCell cell = grid.GetCell(new int2(x, y), SelectedLayer);
                        if (cell.isWalkable)
                        {
                            AddWalkableCellPoints(localLists.walkable, localLists.wall, cellCenter, cubeSize, cell.flags);
                        }
                        else
                        {
                            AddWireCubePoints(localLists.blocked, cellCenter, cubeSize);
                        }
                    }
                    return localLists;
                },
                threadLocalLists =>
                {
                    lock (walkablePoints) walkablePoints.AddRange(threadLocalLists.walkable);
                    lock (blockedPoints) blockedPoints.AddRange(threadLocalLists.blocked);
                    lock (wallPoints) wallPoints.AddRange(threadLocalLists.wall);
                }
            );

            // Batch draw the lines for much higher performance than DrawWireCube in a loop
            if (walkablePoints.Count > 0)
            {
                Handles.color = Color.green;
                Handles.DrawLines(walkablePoints.ToArray());
            }

            if (blockedPoints.Count > 0)
            {
                Handles.color = Color.red;
                Handles.DrawLines(blockedPoints.ToArray());
            }

            // Drawn last so wall edges sit on top of the walkable cube edges
            if (wallPoints.Count > 0)
            {
                Handles.color = WallColor;
                Handles.DrawLines(wallPoints.ToArray());
            }
        }

        private static bool IsVisible(Plane[] planes, Vector3 center, Vector3 extents)
        {
            for (int i = 0; i < planes.Length; i++)
            {
                Vector3 normal = planes[i].normal;
                float distance = planes[i].distance;
                Vector3 maxPoint = center;
                if (normal.x > 0)
                {
                    maxPoint.x += extents.x;
                }
                else
                {
                    maxPoint.x -= extents.x;
                }
                if (normal.y > 0)
                {
                    maxPoint.y += extents.y;
                }
                else
                {
                    maxPoint.y -= extents.y;
                }
                if (normal.z > 0)
                {
                    maxPoint.z += extents.z;
                }
                else
                {
                    maxPoint.z -= extents.z;
                }

                if (Vector3.Dot(normal, maxPoint) + distance < 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static void AddWireCubePoints(List<Vector3> points, Vector3 center, Vector3 size)
        {
            Vector3 height = size * 0.5f;
            Vector3 vertex0 = center + new Vector3(-height.x, -height.y, -height.z);
            Vector3 vertex1 = center + new Vector3(height.x, -height.y, -height.z);
            Vector3 vertex2 = center + new Vector3(height.x, -height.y, height.z);
            Vector3 vertex3 = center + new Vector3(-height.x, -height.y, height.z);
            Vector3 vertex4 = center + new Vector3(-height.x, height.y, -height.z);
            Vector3 vertex5 = center + new Vector3(height.x, height.y, -height.z);
            Vector3 vertex6 = center + new Vector3(height.x, height.y, height.z);
            Vector3 vertex7 = center + new Vector3(-height.x, height.y, height.z);

            points.Add(vertex0);
            points.Add(vertex1);
            points.Add(vertex1);
            points.Add(vertex2);
            points.Add(vertex2);
            points.Add(vertex3);
            points.Add(vertex3);
            points.Add(vertex0);
            points.Add(vertex4);
            points.Add(vertex5);
            points.Add(vertex5);
            points.Add(vertex6);
            points.Add(vertex6);
            points.Add(vertex7);
            points.Add(vertex7);
            points.Add(vertex4);
            points.Add(vertex0);
            points.Add(vertex4);
            points.Add(vertex1);
            points.Add(vertex5);
            points.Add(vertex2);
            points.Add(vertex6);
            points.Add(vertex3);
            points.Add(vertex7);
        }

        /// <summary>
        /// Adds the wire cube for a walkable cell. Edges on a side with a wall go to <paramref name="wallPoints"/>.
        /// Vertical corner edges go to <paramref name="wallPoints"/> if either adjacent side has a wall or the corner has a pillar,
        /// since diagonal movement through that corner is blocked.
        /// </summary>
        private static void AddWalkableCellPoints(List<Vector3> openPoints, List<Vector3> wallPoints, Vector3 center,
            Vector3 size, GridNavMeshCellFlags flags)
        {
            Vector3 height = size * 0.5f;
            Vector3 vertex0 = center + new Vector3(-height.x, -height.y, -height.z);
            Vector3 vertex1 = center + new Vector3(height.x, -height.y, -height.z);
            Vector3 vertex2 = center + new Vector3(height.x, -height.y, height.z);
            Vector3 vertex3 = center + new Vector3(-height.x, -height.y, height.z);
            Vector3 vertex4 = center + new Vector3(-height.x, height.y, -height.z);
            Vector3 vertex5 = center + new Vector3(height.x, height.y, -height.z);
            Vector3 vertex6 = center + new Vector3(height.x, height.y, height.z);
            Vector3 vertex7 = center + new Vector3(-height.x, height.y, height.z);

            bool south = flags.HasFlag(GridNavMeshCellFlags.WallSouth);
            bool east = flags.HasFlag(GridNavMeshCellFlags.WallEast);
            bool north = flags.HasFlag(GridNavMeshCellFlags.WallNorth);
            bool west = flags.HasFlag(GridNavMeshCellFlags.WallWest);

            // Bottom and top edges each belong to a single side
            AddEdge(openPoints, wallPoints, south, vertex0, vertex1);
            AddEdge(openPoints, wallPoints, south, vertex4, vertex5);
            AddEdge(openPoints, wallPoints, east, vertex1, vertex2);
            AddEdge(openPoints, wallPoints, east, vertex5, vertex6);
            AddEdge(openPoints, wallPoints, north, vertex2, vertex3);
            AddEdge(openPoints, wallPoints, north, vertex6, vertex7);
            AddEdge(openPoints, wallPoints, west, vertex3, vertex0);
            AddEdge(openPoints, wallPoints, west, vertex7, vertex4);

            // Vertical edges are the corners
            AddEdge(openPoints, wallPoints,
                south || west || flags.HasFlag(GridNavMeshCellFlags.PillarSouthWest), vertex0, vertex4);
            AddEdge(openPoints, wallPoints,
                south || east || flags.HasFlag(GridNavMeshCellFlags.PillarSouthEast), vertex1, vertex5);
            AddEdge(openPoints, wallPoints,
                north || east || flags.HasFlag(GridNavMeshCellFlags.PillarNorthEast), vertex2, vertex6);
            AddEdge(openPoints, wallPoints,
                north || west || flags.HasFlag(GridNavMeshCellFlags.PillarNorthWest), vertex3, vertex7);
        }

        private static void AddEdge(List<Vector3> openPoints, List<Vector3> wallPoints, bool isBlocked, Vector3 from,
            Vector3 to)
        {
            List<Vector3> points = isBlocked ? wallPoints : openPoints;
            points.Add(from);
            points.Add(to);
        }

        public override void OnInspectorGUI()
        {
            EnableDebugView = EditorGUILayout.Toggle("Enable Grid Debug View", EnableDebugView);
            SelectedLayer = (GridNavMesh.NavMeshLayer)EditorGUILayout.EnumPopup("View Layer", SelectedLayer);

            base.OnInspectorGUI();
            if (GUILayout.Button("Bake"))
            {
                GridNavMesh grid = target as GridNavMesh;
                GridNavMesh.NavMeshLayer[] enumValues = typeof(GridNavMesh.NavMeshLayer)
                    .GetEnumValues()
                    .Cast<GridNavMesh.NavMeshLayer>().ToArray();
                grid.NavMeshData = new();
                grid.SerializedGridNavMeshData = null;
                List<GridNavMeshData> gridNavMeshDatas = new();
                foreach (GridNavMesh.NavMeshLayer layer in enumValues)
                {
                    GridNavMeshData data = CreateInstance<GridNavMeshData>();
                    data.Layer = layer;
                    int2 numCells = data.NumberOfCells = grid.NumberOfCells;
                    data.Values = new GridNavMeshCell[numCells.x * numCells.y];
                    var folderPath = $"Assets/LlamAcademy/LlamaScape/Scenes/";
                    if (!AssetDatabase.IsValidFolder(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                        AssetDatabase.Refresh();
                    }

                    AssetDatabase.CreateAsset(data, $"{folderPath}/{grid.name} {layer} Data.asset");

                    using var state = grid.CheckWalkableState(layer);
                    state.CopyTo(data.Values);
                    EditorUtility.SetDirty(data);
                    AssetDatabase.SaveAssetIfDirty(data);
                    if (!grid.NavMeshData.TryAdd(layer, data))
                    {
                        grid.NavMeshData[layer] = data;
                    }

                    gridNavMeshDatas.Add(data);
                }

                grid.SerializedGridNavMeshData = gridNavMeshDatas.ToArray();
            }
        }
    }
}
