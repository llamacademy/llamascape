using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace LlamAcademy.LlamaScape.World
{
    // The same approach as the Spline package's extruder, rewritten for a flat strip so width can vary along the length, with proper UVs and a back face.
    // Made explicitly for the banner under the logo.
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SplineBanner : MonoBehaviour
    {
        [SerializeField] private SplineContainer Container;
        [SerializeField, Min(0.01f)] private float SegmentsPerUnit = 4;
        [SerializeField, Min(0)] private float MaxWidth = 1f;
        [SerializeField, Min(0.01f)] private float TextureLength = 1f;
        [SerializeField] private AnimationCurve WidthOverLength = AnimationCurve.Linear(0, 1, 1, 1);

        private Mesh Mesh;
        private Matrix4x4 LastLocalToWorld;
        private Matrix4x4 LastContainerLocalToWorld;

        private readonly List<Vector3> Vertices = new();
        private readonly List<Vector3> Normals = new();
        private readonly List<Vector2> UVs = new();
        private readonly List<int> Triangles = new();

        private void Reset()
        {
            TryGetComponent(out Container);
            Rebuild();
        }

        private void OnEnable()
        {
            Mesh = new Mesh { name = "Spline Banner", hideFlags = HideFlags.DontSave };
            GetComponent<MeshFilter>().sharedMesh = Mesh;
            Spline.Changed += OnSplineChanged;
#if UNITY_EDITOR
            UnityEditor.Undo.undoRedoPerformed += Rebuild;
#endif
            Rebuild();
        }

        private void OnDisable()
        {
            Spline.Changed -= OnSplineChanged;
#if UNITY_EDITOR
            UnityEditor.Undo.undoRedoPerformed -= Rebuild;
#endif

            if (Application.isPlaying)
            {
                Destroy(Mesh);
            }
            else
            {
                DestroyImmediate(Mesh);
            }

            Mesh = null;
        }

        private void OnValidate()
        {
            Rebuild();
        }

        private void Update()
        {
            if (Container == null) return;

            if (transform.localToWorldMatrix != LastLocalToWorld
                || Container.transform.localToWorldMatrix != LastContainerLocalToWorld)
            {
                Rebuild();
            }
        }

        private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modification)
        {
            if (Container != null && Container.Spline == spline)
            {
                Rebuild();
            }
        }

        public void Rebuild()
        {
            if (Mesh == null) return;

            Mesh.Clear();
            Vertices.Clear();
            Normals.Clear();
            UVs.Clear();
            Triangles.Clear();

            if (Container == null || Container.Spline == null || Container.Spline.Count < 2) return;

            LastLocalToWorld = transform.localToWorldMatrix;
            LastContainerLocalToWorld = Container.transform.localToWorldMatrix;

            float length = Container.CalculateLength();
            int rings = Mathf.Max(2, Mathf.CeilToInt(length * SegmentsPerUnit) + 1);

            for (int i = 0; i < rings; i++)
            {
                float t = i / (rings - 1f);
                EvaluateFrame(t, out Vector3 position, out Vector3 right, out Vector3 normal);

                float width = MaxWidth * WidthOverLength.Evaluate(t);
                Vector3 center = transform.InverseTransformPoint(position);
                Vector3 halfWidth = transform.InverseTransformVector(right * (width * 0.5f));
                Vector3 localNormal = transform.InverseTransformDirection(normal);
                float u = t * length / TextureLength;

                Vertices.Add(center - halfWidth);
                Vertices.Add(center + halfWidth);
                Normals.Add(localNormal);
                Normals.Add(localNormal);
                UVs.Add(new Vector2(u, 1));
                UVs.Add(new Vector2(u, 0));
            }

            int backOffset = Vertices.Count;
            for (int i = 0; i < backOffset; i++)
            {
                Vertices.Add(Vertices[i]);
                Normals.Add(-Normals[i]);
                UVs.Add(UVs[i]);
            }

            for (int i = 0; i < rings - 1; i++)
            {
                int left = i * 2;
                int right = left + 1;
                int nextLeft = left + 2;
                int nextRight = left + 3;

                Triangles.Add(left);
                Triangles.Add(nextLeft);
                Triangles.Add(nextRight);
                Triangles.Add(left);
                Triangles.Add(nextRight);
                Triangles.Add(right);

                Triangles.Add(backOffset + left);
                Triangles.Add(backOffset + nextRight);
                Triangles.Add(backOffset + nextLeft);
                Triangles.Add(backOffset + left);
                Triangles.Add(backOffset + right);
                Triangles.Add(backOffset + nextRight);
            }

            Mesh.SetVertices(Vertices);
            Mesh.SetNormals(Normals);
            Mesh.SetUVs(0, UVs);
            Mesh.SetTriangles(Triangles, 0);
            Mesh.RecalculateTangents();
            Mesh.RecalculateBounds();
        }

        /// <summary>
        /// Returns the world-space position, sideways direction, and face normal of the spline at t, nudging t
        /// slightly when the tangent degenerates at an endpoint.
        /// </summary>
        private void EvaluateFrame(float t, out Vector3 position, out Vector3 right, out Vector3 normal)
        {
            Container.Evaluate(t, out float3 splinePosition, out float3 tangent, out float3 up);

            if (math.lengthsq(tangent) < 1e-8f)
            {
                Container.Evaluate(math.clamp(t + (t < 1f ? 1e-4f : -1e-4f), 0f, 1f), out _, out tangent, out up);
            }

            Vector3 forward = math.normalizesafe(tangent);
            position = splinePosition;
            right = Vector3.Cross(up, forward).normalized;
            normal = Vector3.Cross(forward, right);
        }
    }
}
