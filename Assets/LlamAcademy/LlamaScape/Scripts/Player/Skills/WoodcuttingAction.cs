using System;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Ticker;
using LlamAcademy.LlamaScape.World;
using Unity.Mathematics;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    public class WoodcuttingAction : ISkillAction
    {
        private readonly BaseTree Tree;
        private readonly Player Player;
        private readonly Woodcutting Skill;
        private const int INTERACTION_RANGE = 1;

        private int LastInteractionTick;
        private bool IsFacingTree;

        public int Priority => ITickable.ACTION_PRIORITY;
        public string AnimationParameter { get; }
        public event Action<bool> OnCompletedOrCancelled;
        public event Action OnPerformed;

        public WoodcuttingAction(BaseTree tree, Player player, Woodcutting skill)
        {
            Tree = tree;
            Player = player;
            Skill = skill;
            AnimationParameter = skill.GetToolAnimationParameter(player);
        }

        public void Start()
        {
            LastInteractionTick = 0;
            IsFacingTree = false;

            Tree.OnDepleted += HandleDepletion;
            Tree.OnSuccessfulGather += HandleGather;
            Player.Movement.OnMovementCompleted += HandleMovementCompleted;
            Player.Context.WornEquipment.OnEquipmentChange += HandleEquipmentChange;

            Player.Movement.RequestEnable();
            Player.Movement.CalculatePath(Tree.WorldPosition, false, true, INTERACTION_RANGE);
        }

        public void Tick()
        {
            if (Tree == null || Tree.IsDepleted || Player.Context.Inventory.IsFull || !Skill.CanUse(Tree, Player))
            {
                Cancel();
                return;
            }

            if (!Player.Movement.HasArrived) return;

            if (Player.Movement.IsEnabled)
            {
                Player.Movement.RequestDisable();
            }

            // Spends the first Tick after arrival turning to the tree. This appears to be OSRS behavior.
            if (!IsFacingTree)
            {
                Player.LookAt.SetLookTarget(Tree.transform);
                IsFacingTree = true;
                return;
            }

            if (LastInteractionTick + Tree.InteractionRate <= GlobalGameTicker.Instance.Tick)
            {
                OnPerformed?.Invoke();
                Tree.Interact();
                LastInteractionTick = GlobalGameTicker.Instance.Tick;
            }
        }

        public void Cancel() => Finish(false);

        private void HandleDepletion() => Finish(true);

        private void HandleGather(ItemSO gathered) => Skill.GrantExperience(gathered.GatherExperience);

        private void HandleMovementCompleted()
        {
            if (!IsInInteractionRange())
            {
                Cancel();
            }
        }

        private void HandleEquipmentChange(EquipmentSlot slot, ItemSO previousItem, ItemSO nextItem) => Cancel();

        /// <summary>
        /// Orthogonal adjacency check: Manhattan distance between the player's tile and the tree's tile. Guards
        /// against the pathfinder "arriving" on a best-effort tile when the tree can't be reached.
        /// </summary>
        private bool IsInInteractionRange()
        {
            int2 playerTile = Player.Movement.CurrentTile;
            int2 treeTile = Player.Movement.ConvertWorldPositionToGridPosition(Tree.WorldPosition);
            int2 delta = math.abs(playerTile - treeTile);
            return delta.x + delta.y == INTERACTION_RANGE;
        }

        /// <summary>
        /// Unsubscribes from the tree, movement, and equipment changes. Then reports completion. Ticker unregistration
        /// and movement cleanup are owned by PlayerInteractionManager.
        /// </summary>
        private void Finish(bool success)
        {
            Tree.OnDepleted -= HandleDepletion;
            Tree.OnSuccessfulGather -= HandleGather;
            Player.Movement.OnMovementCompleted -= HandleMovementCompleted;
            Player.Context.WornEquipment.OnEquipmentChange -= HandleEquipmentChange;
            Player.LookAt.ClearLookTarget();

            OnCompletedOrCancelled?.Invoke(success);
        }
    }
}
