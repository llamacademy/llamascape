using System;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LlamAcademy.LlamaScape.NPC
{
    [RequireComponent(typeof(PathMover))]
    public class MoveWithinArea : AbstractTickable
    {
        [SerializeField] private BoxCollider MovementArea;
        [SerializeField] private Vector2Int TickWaitRange = new(5, 15);
        [SerializeField] private int MaxMovementLength = 8;

        private PathMover Movement;

        private void Awake()
        {
            Movement = GetComponent<PathMover>();
        }

        private void OnEnable()
        {
            TickRate = Random.Range(TickWaitRange.x, TickWaitRange.y);
            GlobalGameTicker.Instance.RegisterTickable(this);
        }

        private void OnDisable()
        {
            Movement.OnMovementCompleted -= HandleMovementCompleted;
            if (GlobalGameTicker.Instance != null)
            {
                GlobalGameTicker.Instance.UnregisterTickable(this);
            }
        }
        
        protected override void DoTick()
        {
            // Pick a random location nearby, within MaxMovementLength tiles that is still within the bounds of MovementArea
            Vector3 targetLocation = new (
                Mathf.Clamp(Random.Range(transform.position.x - MaxMovementLength, transform.position.x + MaxMovementLength), MovementArea.bounds.min.x, MovementArea.bounds.max.x),
                transform.position.y,
                Mathf.Clamp(Random.Range(transform.position.z - MaxMovementLength, transform.position.z + MaxMovementLength), MovementArea.bounds.min.z, MovementArea.bounds.max.z)
            );

            int tilesToMove = Movement.CalculatePath(targetLocation);

            TickRate = tilesToMove + Random.Range(TickWaitRange.x, TickWaitRange.y);

            Movement.OnMovementCompleted += HandleMovementCompleted;
        }

        private void HandleMovementCompleted()
        {
            Movement.OnMovementCompleted -= HandleMovementCompleted;
        }
    }
}
