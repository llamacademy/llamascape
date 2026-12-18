using System.Collections;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;

namespace LlamAcademy.LlamaScape.NPC
{
    [RequireComponent(typeof(PathMover))]
    public class Patrol : MonoBehaviour
    {
        [SerializeField] private Transform[] Waypoints;

        [SerializeField] private int WaitAtPointTicks = 2;

        private PathMover Movement;
        private int PathIndex = 0;

        private void Awake()
        {
            Movement = GetComponent<PathMover>();
            if (Waypoints.Length == 0)
            {
                enabled = false;
            }
        }

        private void Start()
        {
            Movement.OnMovementCompleted += HandleMovementComplete;
            Movement.CalculatePath(Waypoints[0].position);
        }

        private void HandleMovementComplete()
        {
            PathIndex++;
            if (PathIndex >= Waypoints.Length)
            {
                PathIndex = 0;
            }

            StartCoroutine(DelayTicks());
        }

        /// <summary>
        /// Holds the NPC at the Waypoint it arrived on. The PathMover stays registered but has no
        /// Tiles left to walk, so it does nothing until the next Path is calculated.
        /// </summary>
        private IEnumerator DelayTicks()
        {
            yield return new WaitForSeconds(GlobalGameTicker.TICK_RATE * WaitAtPointTicks);
            Movement.CalculatePath(Waypoints[PathIndex].position);
        }
    }
}
