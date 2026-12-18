using System;
using LlamAcademy.LlamaScape.Combat;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Ticker;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    /// <summary>
    /// Base for attacking a target. Owns closing in, stopping in range, the shared attack timer on
    /// <see cref="Player.NextAttackTick"/>, and finishing when the target dies, is unreachable, or equipment changes.
    /// Concrete actions only supply their attack range and what a single attack does.
    /// </summary>
    public abstract class CombatAction : ISkillAction
    {
        public IAttackableTarget Target { get; }
        public Player Player { get; }
        public string AnimationParameter { get; }

        private readonly CombatPositioning Positioning;
        private bool HasReachedTarget;

        public int Priority => ITickable.ACTION_PRIORITY;
        public event Action<bool> OnCompletedOrCancelled;
        public event Action OnPerformed;

        protected abstract int AttackRange { get; }

        protected CombatAction(IAttackableTarget target, Player player)
        {
            Target = target;
            Player = player;
            Positioning = new CombatPositioning(player.Movement, target.Transform);
            AnimationParameter = player.Context.WornEquipment.GetAttackAnimationParameter();
        }

        public void Start()
        {
            Player.Movement.OnMovementCompleted += HandleMovementCompleted;
            Player.Context.WornEquipment.OnEquipmentChange += HandleEquipmentChange;

            if (Positioning.IsInAttackRange(AttackRange))
            {
                Positioning.StopClosingIn();
            }
            else
            {
                Positioning.CloseIn();
            }
        }

        public void Tick()
        {
            if (IsTargetDead())
            {
                Finish(true);
                return;
            }

            Player.LookAt.SetLookTarget(Target.Transform);

            if (!Positioning.IsInAttackRange(AttackRange))
            {
                if (HasReachedTarget)
                {
                    return;
                }

                if (!Positioning.IsClosingIn)
                {
                    Positioning.CloseIn();
                }

                return;
            }

            HasReachedTarget = true;

            if (Positioning.IsClosingIn)
            {
                Positioning.StopClosingIn();
            }

            if (Player.Movement.IsEnabled)
            {
                Player.Movement.RequestDisable();
            }

            if (Player.NextAttackTick <= GlobalGameTicker.Instance.Tick)
            {
                DoAttack();

                if (IsTargetDead())
                {
                    Finish(true);
                }
            }
        }

        public void Cancel() => Finish(false);

        /// <summary>
        /// Performs one attack and sets <see cref="Player.NextAttackTick"/>. Only called when the target is in range
        /// and the attack timer has elapsed.
        /// </summary>
        protected abstract void DoAttack();

        /// <summary>
        /// Signals one attack. Called the frame the moment the attack actually happens.
        /// </summary>
        protected void RaisePerformed() => OnPerformed?.Invoke();

        protected bool IsTargetDead()
        {
            return DamageableUtils.IsDestroyed(Target) || Target.CurrentHealth <= 0;
        }

        private void HandleMovementCompleted()
        {
            if (!IsTargetDead() && Positioning.IsUnreachable(AttackRange))
            {
                Cancel();
            }
        }

        private void HandleEquipmentChange(EquipmentSlot slot, ItemSO previousItem, ItemSO nextItem) => Cancel();

        private void Finish(bool success)
        {
            Player.Movement.OnMovementCompleted -= HandleMovementCompleted;
            Player.Context.WornEquipment.OnEquipmentChange -= HandleEquipmentChange;
            Player.Movement.CancelFollowingTarget();
            Player.LookAt.ClearLookTarget();

            OnCompletedOrCancelled?.Invoke(success);
        }
    }
}
