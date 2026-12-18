using System.Collections;
using System.Text;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Pathfinding.Demo
{
    public class ClickToWalk : MonoBehaviour
    {
        [SerializeField] private float heightOffset = 1.5f;
        [SerializeField] private float maxClickDistance = 1000;
        [SerializeField] private GridNavMesh navMesh;
        [SerializeField] private float timeBetweenSteps = .1f;
        [SerializeField] private GameObject trueTileHighlight;
        [SerializeField] private Transform toggleTarget;

        public int2 CurrentTile { get; private set; }

        private GridNavMesh.PathResult path;
        private System.Diagnostics.Stopwatch timer;

        private Coroutine movementCoroutine;
        private Coroutine pathPendingCoroutine;

        private void Start()
        {
            CurrentTile = navMesh.GetCoordinates(transform.position);
            trueTileHighlight.transform.position = navMesh.GetWorldPosition(navMesh.GetCoordinates(transform.position));
        }

        private void OnDestroy()
        {
            path.Complete();
            path.Dispose();
        }

        public void StartMoving(Vector3 worldPosition)
        {
            int2 end = navMesh.GetCoordinates(worldPosition);
            timer = System.Diagnostics.Stopwatch.StartNew();
            var result = navMesh.GetPath(CurrentTile, end, GridNavMesh.NavMeshLayer.Player, false, Allocator.Persistent);
            path.Complete();
            path.Dispose();
            path = result;
            if (pathPendingCoroutine != null)
            {
                StopCoroutine(pathPendingCoroutine);
            }

            pathPendingCoroutine = StartCoroutine(FindPathAndMove());
        }

        private IEnumerator FindPathAndMove()
        {
            while (!path.IsComplete)
            {
                yield return null;
            }

            path.Handle.Complete();
            timer.Stop();
            Debug.Log(
                $"Got path({path.Length.Value}):: ({timer.ElapsedMilliseconds}): {Stringify(path.Steps, path.Length.Value)}");
            if (!path.IsValid)
            {
                path.Dispose();
                yield break;
            }

            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }

            movementCoroutine = StartCoroutine(TravelPath());
        }

        // TODO: migrate this to global tick timer. For now it's fine.
        private IEnumerator TravelPath()
        {
            var wait = new WaitForSeconds(timeBetweenSteps);

            int length = path.Length.Value;
            for (int i = 0; i < length; ++i)
            {
                StartCoroutine(DoSmoothMovement(navMesh.GetWorldPosition(path.Steps[i]) + Vector3.up * heightOffset));
                CurrentTile = path.Steps[i];
                trueTileHighlight.transform.position = navMesh.GetWorldPosition(path.Steps[i]);
                yield return wait;
            }

            path.Dispose();
        }

        private IEnumerator DoSmoothMovement(Vector3 targetTile)
        {
            float time = 0;
            float lerpSpeed = 1 / timeBetweenSteps;
            Vector3 startPosition = transform.position;
            Quaternion endRotation = Quaternion.LookRotation((targetTile - startPosition).normalized);
            Quaternion startRotation = transform.rotation;
            while (time < 1)
            {
                transform.rotation = Quaternion.Slerp(startRotation, endRotation, time);
                transform.position = Vector3.Lerp(startPosition, targetTile, time);
                time += Time.deltaTime * lerpSpeed;
                yield return null;
            }

            transform.position = targetTile;
        }

        private string Stringify(NativeArray<int2> array, int size)
        {
            if (size == 0)
            {
                return "[]";
            }

            StringBuilder sb = new("[");
            for (int i = 0; i < size; ++i)
            {
                var item = array[i];
                sb.Append("(").Append(item.x).Append(", ").Append(item.y).Append(")");
                sb.Append(", ");
            }

            sb.Append("]");
            return sb.ToString();
        }
    }
}
