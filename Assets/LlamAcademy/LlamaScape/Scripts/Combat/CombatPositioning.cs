using Unity.Mathematics;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Combat
{
    /// <summary>
    /// This decides whether the attacker is in attack range and drives closing in on, and stopping at the target.
    /// Movement will tell us whether we have line of sight. This also considers non-walls can be
    /// attacked over if attack range is > 1.
    /// </summary>
    public class CombatPositioning
    {
        private readonly PathMover Movement;
        private readonly Transform Target;

        public bool IsClosingIn => Movement.IsFollowingTarget;

        public CombatPositioning(PathMover movement, Transform target)
        {
            Movement = movement;
            Target = target;
        }

        public void CloseIn()
        {
            Movement.RequestEnable();
            Movement.FollowTarget(Target);
        }

        public void StopClosingIn()
        {
            Movement.CalculatePath(Movement.CurrentTile);
        }

        /// <summary>
        /// Whether the attacker finished closing in without getting in range, e.g. the target is walled off. Guards
        /// against the pathfinder "arriving" on a best-effort tile.
        /// </summary>
        public bool IsUnreachable(int attackRange)
        {
            return IsClosingIn && !IsInAttackRange(attackRange);
        }

        /// <summary>
        /// The target must be in line of sight and within <paramref name="attackRange"/> Chebyshev tiles. Standard
        /// melee (range 1) additionally only reaches the four orthogonal neighbours. Longer reach (halberds, bows) can
        /// also hit diagonally.
        /// </summary>
        public bool IsInAttackRange(int attackRange)
        {
            int2 attackerTile = Movement.CurrentTile;
            int2 targetTile = Target.TryGetComponent(out PathMover targetMover)
                ? targetMover.CurrentTile
                : Movement.ConvertWorldPositionToGridPosition(Target.position);

            if (!Movement.HasLineOfSightTo(targetTile, out int distance) || distance == 0 || distance > attackRange)
            {
                return false;
            }

            if (attackRange > 1)
            {
                return true;
            }

            int2 delta = math.abs(attackerTile - targetTile);
            return delta.x + delta.y == 1;
        }
    }
}
