using System;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.Pathfinding;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Events;
using LlamAcademy.LlamaScape.Ticker;
using LlamAcademy.LlamaScape.Utils;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace LlamAcademy.LlamaScape
{
    /// <summary>
    /// Moves on the GridNavMesh.
    /// This component should not have .enabled toggled because it will cause jitter.
    /// Instead, use RequestDisable() RequestEnable() which will keep animation smoothly working with the tick system.
    /// </summary>
    [RequireComponent(typeof(LookAt))]
    public class PathMover : AbstractTickable, IMoveable
    {
        public Vector3 WorldPosition => transform.position;
        [field: SerializeField] public bool IsTileBlocking { get; private set; } = true;

        [SerializeField] private float HeightOffset = 1.5f;
        [SerializeField] private GridNavMesh NavMesh;
        [SerializeField] private GridNavMesh.NavMeshLayer WalkableLayer;
        [SerializeField] private bool ShowTrueTile;
        [SerializeField] private GameObject TrueTileHighlight;
        [SerializeField] private bool ShowDestinationTile;
        [SerializeField] private GameObject DestinationTileHighlight;

        [field: SerializeField] public int TilesPerTick { get; private set; } = 1;
        [field: SerializeField] public int2 CurrentTile { get; private set; }
        [field: SerializeField] public bool IsMoving { get; private set; }
        [SerializeField] private int TileRange = 1;
        public int LastMoveAmount;

        private int RemainingSteps
        {
            get
            {
                if (IsMoving && Path.IsValid)
                {
                    return Path.Length.Value - 1 - PathIndex;
                }

                return 0;
            }
        }

        public event Action OnMovementCompleted;
        public event Action<bool> RunStateChanged;
        public event Action<int> OnMove;

        private GridNavMesh.PathResult Path;
        private int PathIndex;
        public bool HasArrived { get; private set; }
        private int2 Destination;
        private float LastTickTime;
        private Vector3 LastPosition;
        private Vector3 TargetPosition;
        private LookAt LookAt;
        public bool IsEnabled { get; private set; }

        private Transform Target;
        public bool IsFollowingTarget => Target != null;

        private void Awake()
        {
            LookAt = GetComponent<LookAt>();
        }

        private void OnEnable()
        {
            LastPosition = TargetPosition;
            LastTickTime = Time.time;
            
            CurrentTile = NavMesh.GetCoordinates(transform.position);
            Vector3 worldPosition = NavMesh.GetWorldPosition(NavMesh.GetCoordinates(transform.position));
            if (TrueTileHighlight != null)
            {
                TrueTileHighlight.transform.position = worldPosition;
            }

            CalculatePath(transform.position);
            TargetPosition = worldPosition + Vector3.up * HeightOffset;
            LastPosition = TargetPosition;
            IsEnabled = true;

            Bus<MoveableSpawnEvent>.Raise(new MoveableSpawnEvent(this));
            Bus<TilesInvalidatedEvent>.OnEvent += HandleTilesInvalidated;
            GlobalGameTicker.Instance.RegisterTickable(this);
            SetWalking();
        }

        private void OnDisable()
        {
            Bus<TilesInvalidatedEvent>.OnEvent -= HandleTilesInvalidated;
            Path.Complete();
            Path.Dispose();
            Bus<MoveableDeathEvent>.Raise(new MoveableDeathEvent(this));
            
            if (GlobalGameTicker.Instance != null)
            {
                GlobalGameTicker.Instance.UnregisterTickable(this);
            }
        }

        private void HandleTilesInvalidated(TilesInvalidatedEvent evt)
        {
            if (evt.Layer != WalkableLayer) return;
            if (!IsMoving || !Path.IsValid) return;
            if (Target != null) return;

            int length = Path.Length.Value;
            IReadOnlyList<int2> invalidatedTiles = evt.UnwalkableTiles;
            int invalidatedCount = invalidatedTiles.Count;

            for (int i = PathIndex; i < length; i++)
            {
                int2 step = Path.Steps[i];
                for (int j = 0; j < invalidatedCount; j++)
                {
                    if (step.x == invalidatedTiles[j].x && step.y == invalidatedTiles[j].y)
                    {
                        // recalculate path if one of the key tiles in the path was invalidated.
                        DoCalculatePath(Destination);
                        return;
                    }
                }
            }
        }

        public void FollowTarget(Transform target, int tileRange = 1)
        {
            TileRange = tileRange;
            Target = target;
            if (Target.TryGetComponent(out PathMover mover))
            {
                CalculatePath(mover.CurrentTile, false, false, tileRange);
            }
            else
            {
                CalculatePath(Target.transform.position, false, false, tileRange);
            }
        }

        public void CancelFollowingTarget(bool moveToLastLocation = false)
        {
            if (moveToLastLocation)
            {
                FollowTarget(Target);
            }

            Target = null;
        }

        public int CalculatePath(int2 gridPosition, bool shouldMoveToExactLocation = true,
            bool shouldClearFollowTarget = true, int tileRange = 1)
        {
            TileRange = tileRange;
            if (shouldClearFollowTarget)
            {
                CancelFollowingTarget();
            }

            return DoCalculatePath(gridPosition, shouldMoveToExactLocation);
        }

        public int CalculatePath(Vector3 worldPosition, bool shouldMoveToExactLocation = true,
            bool shouldClearFollowTarget = true, int tileRange = 1)
        {
            TileRange = tileRange;
            if (shouldClearFollowTarget)
            {
                CancelFollowingTarget();
            }

            int2 pathEnd = NavMesh.GetCoordinates(worldPosition);
            return DoCalculatePath(pathEnd, shouldMoveToExactLocation);
        }

        private int DoCalculatePath(int2 gridPosition, bool shouldMoveToExactLocation = true)
        {
            Destination = gridPosition;
            GridNavMesh.PathResult pathResult = NavMesh.GetPath(
                CurrentTile,
                gridPosition,
                WalkableLayer,
                !shouldMoveToExactLocation,
                Allocator.Persistent
            );
            Path.Complete();
            Path.Dispose();
            Path = pathResult;
            PathIndex = 0;
            HasArrived = false;
            Path.Complete();
            if (pathResult.Length.Value == 1 && CurrentTile.x == Path.Steps[0].x && CurrentTile.y == Path.Steps[0].y)
            {
                return 0;
            }

            if (ShowDestinationTile)
            {
                // tile highlights are very thin, need to be positioned up half a unit to vertically center on the tile.
                DestinationTileHighlight.gameObject.SetActive(true);
                DestinationTileHighlight.transform.position = NavMesh.GetWorldPosition(Path.Steps[pathResult.Length.Value - 1]) + Vector3.up * 0.5f;
            }

            return pathResult.Length.Value;
        }

        /// <summary>
        /// Instantly moves to the worldPosition, cancelling any Path or follow.
        /// </summary>
        public void Teleport(Vector3 worldPosition)
        {
            CancelFollowingTarget();
            CurrentTile = NavMesh.GetCoordinates(worldPosition);
            TargetPosition = NavMesh.GetWorldPosition(CurrentTile) + Vector3.up * HeightOffset;
            LastPosition = TargetPosition;
            transform.position = TargetPosition;
            DoCalculatePath(CurrentTile);

            if (ShowTrueTile)
            {
                TrueTileHighlight.transform.position = NavMesh.GetWorldPosition(CurrentTile) + Vector3.up * 0.5f;
            }
        }

        public Vector3 ConvertGridPositionToWorldPosition(int2 step)
        {
            return NavMesh.GetWorldPosition(step);
        }

        public int2 ConvertWorldPositionToGridPosition(Vector3 worldPosition)
        {
            return NavMesh.GetCoordinates(worldPosition);
        }

        /// <summary>
        /// Checks whether this agent has line of sight from its current Tile to <paramref name="tile"/>.
        /// </summary>
        /// <param name="tile">The Tile to look toward.</param>
        /// <param name="distance">
        /// The Chebyshev distance in Tiles between the current Tile and <paramref name="tile"/>.
        /// Set whether or not line of sight is clear.
        /// </param>
        public bool HasLineOfSightTo(int2 tile, out int distance)
        {
            return LineOfSightChecker.HasLineOfSight(NavMesh, CurrentTile, tile, out distance);
        }

        public void SetRunning()
        {
            TilesPerTick = 2;
            RunStateChanged?.Invoke(true);
        }

        public void SetWalking()
        {
            TilesPerTick = 1;
            RunStateChanged?.Invoke(false);
        }

        protected override void DoTick()
        {
            if (!Path.IsComplete) return;

            Path.Handle.Complete();
            if (!Path.IsValid) return;

            // force path recalculation if we're following a target.
            if (Target != null)
            {
                FollowTarget(Target, TileRange);
            }

            int length = Path.Length.Value;
            if (PathIndex < Mathf.Clamp(length - TileRange, 0, length))
            {
                CancelInvoke();
                IsMoving = true;
                LastMoveAmount = 0;
                for (int i = 0; i < TilesPerTick; i++)
                {
                    if (PathIndex < length - TileRange)
                    {
                        LastMoveAmount++;
                        PathIndex++;
                    }
                }

                CurrentTile = Path.Steps[PathIndex];
                if (ShowTrueTile)
                {
                    // tile highlights are very thin, need to be positioned up half a unit to vertically center on the tile.
                    TrueTileHighlight.transform.position = NavMesh.GetWorldPosition(Path.Steps[PathIndex]) + Vector3.up * 0.5f;
                }

                LastPosition = transform.position;
                TargetPosition = NavMesh.GetWorldPosition(Path.Steps[PathIndex]) + Vector3.up * HeightOffset;
                LookAt.SetTravelDirection(TargetPosition - LastPosition);
                LastTickTime = Time.time;
                OnMove?.Invoke(LastMoveAmount);
            }
            else
            {
                if (HasArrived) return;

                HasArrived = true;
                if (ShowDestinationTile)
                {
                    DestinationTileHighlight.gameObject.SetActive(false);
                }
                Invoke(nameof(SetNotMoving), GlobalGameTicker.TICK_RATE);
                OnMovementCompleted?.Invoke();
            }
        }

        private void Update()
        {
            if (!IsEnabled) return;
            float time = (Time.time - LastTickTime) * (1 / GlobalGameTicker.TICK_RATE);
            transform.position = Vector3.Lerp(LastPosition, TargetPosition, time);
        }

        private void SetNotMoving()
        {
            IsMoving = false;
        }

        public void RequestDisable()
        {
            if (!IsEnabled) return;

            float time = (Time.time - LastTickTime) * (1 / GlobalGameTicker.TICK_RATE);
            if (time > 1)
            {
                CancelInvoke();
                Invoke(nameof(DoDisable), 1 - time);
            }
        }

        public void RequestEnable()
        {
            IsEnabled = true;
        }

        private void DoDisable()
        {
            IsEnabled = false;
            IsMoving = false;
        }

#if UNITY_EDITOR
        /// <summary>
        /// The world positions of the Tiles remaining in the current Path, for Editor gizmo drawing.
        /// Empty when there is no valid Path.
        /// </summary>
        public Vector3[] GetRemainingPathWorldPositions()
        {
            if (!Path.IsValid)
            {
                return Array.Empty<Vector3>();
            }

            int remainingSteps = RemainingSteps;
            Vector3[] worldPositions = new Vector3[remainingSteps];
            int offset = Path.Length.Value - remainingSteps;
            for (int i = 0; i < remainingSteps; i++)
            {
                worldPositions[i] = NavMesh.GetWorldPosition(Path.Steps[i + offset]);
            }

            return worldPositions;
        }

        /// <summary>
        /// The world position of the final Tile in the current Path, for Editor gizmo drawing.
        /// </summary>
        /// <returns>False when there is no valid Path to draw a destination for.</returns>
        public bool TryGetDestinationWorldPosition(out Vector3 worldPosition)
        {
            if (!Path.IsValid || Path.Length.Value <= 0)
            {
                worldPosition = default;
                return false;
            }

            worldPosition = NavMesh.GetWorldPosition(Path.Steps[Path.Length.Value - 1]);
            return true;
        }
#endif
    }
}
