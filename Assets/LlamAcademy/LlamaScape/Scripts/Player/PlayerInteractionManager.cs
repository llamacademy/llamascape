using System;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.Player.Skills;
using LlamAcademy.LlamaScape.UI;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Player
{
    public class PlayerInteractionManager : MonoBehaviour
    {
        public event Action<ISkillAction> OnActiveActionChanged;

        [SerializeField] private Player Player;
        [SerializeField] private InputHandler InputHandler;
        [SerializeField] private PathMover Movement;
        [SerializeField] private CapsuleCollider Collider;

        // These will give Null Reference Exceptions if not assigned in the Editor.
        private PlayerInventorySO Inventory => Player.Context.Inventory;
        private WornEquipmentSO EquippedItems => Player.Context.WornEquipment;
        private SkillsSO Skills => Player.Context.Skills;
        private RunEnergySO RunEnergySO => Player.Context.RunEnergy;

        [Header("Debug")]
        private PlayerAction QueuedAction;
        [SerializeField] private SkillSO ActiveSkill;
        public ISkillAction ActiveAction { get; private set; }

        private void OnEnable()
        {
            RunEnergySO.UpdatePathMover(Movement);
            GlobalGameTicker.Instance.RegisterTickable(RunEnergySO);
        }

        private void Start()
        {
            Bus<PlayerClickEvent>.OnEvent += HandlePlayerClick;
            Bus<UICommandIssuedEvent>.OnEvent += HandleUIActionClick;
            Bus<DropItemRequestEvent>.OnEvent += HandleDropItemRequest;
            Bus<EquipItemRequestEvent>.OnEvent += HandleEquipItemRequest;
            Bus<UnequipItemRequestEvent>.OnEvent += HandleUnequipItemRequest;
            Bus<PlayerDeathEvent>.OnEvent += HandlePlayerDeath;
        }

        private void OnDisable()
        {
            Bus<PlayerClickEvent>.OnEvent -= HandlePlayerClick;
            Bus<UICommandIssuedEvent>.OnEvent -= HandleUIActionClick;
            Bus<DropItemRequestEvent>.OnEvent -= HandleDropItemRequest;
            Bus<EquipItemRequestEvent>.OnEvent -= HandleEquipItemRequest;
            Bus<UnequipItemRequestEvent>.OnEvent -= HandleUnequipItemRequest;
            Bus<PlayerDeathEvent>.OnEvent -= HandlePlayerDeath;
            Movement.OnMovementCompleted -= HandleMovementCompleted;

            if (GlobalGameTicker.Instance != null)
            {
                GlobalGameTicker.Instance.UnregisterTickable(RunEnergySO);
            }
            RunEnergySO.ClearPathMover(Movement);
        }

        private void HandlePlayerDeath(PlayerDeathEvent evt)
        {
            CancelCurrentCommand();
            Movement.CalculatePath(Movement.CurrentTile);
        }

        private void HandleUIActionClick(UICommandIssuedEvent evt)
        {
            if (Player.IsDead) return;

            ExecuteContextAction(evt.Action, evt.Interactable);
        }

        private void HandleDropItemRequest(DropItemRequestEvent evt)
        {
            GlobalGameTicker.Instance.RegisterSingleTickAction(() =>
            {
                Inventory.Remove(evt.Item);
                GameObject groundGameObject = Instantiate(
                    evt.Item.GroundPrefab,
                    transform.position - Vector3.up * Collider.height / 2f,
                    evt.Item.GroundPrefab.transform.rotation
                );

                if (groundGameObject.TryGetComponent(out GroundItem groundItem))
                {
                    groundItem.Item = evt.Item;
                }
            });
        }

        private void HandleEquipItemRequest(EquipItemRequestEvent evt)
        {
            GlobalGameTicker.Instance.RegisterSingleTickAction(() =>
            {
                Inventory.Remove(evt.Item);
                EquippedItems.EquipItem(evt.Item);
            });
        }

        private void HandleUnequipItemRequest(UnequipItemRequestEvent evt)
        {
            GlobalGameTicker.Instance.RegisterSingleTickAction(() => { EquippedItems.UnequipItem(evt.Item); });
        }

        private void HandlePlayerClick(PlayerClickEvent evt)
        {
            if (Player.IsDead || evt.MouseButton != MouseButton.LeftMouse || evt.HitObjects == null) return;

            if (!TryGetLeftClickAction(evt.HitObjects, out ContextAction action, out IInteractable target))
            {
                CancelCurrentCommand();
                if (Movement.CalculatePath(evt.WorldPosition) > 0)
                {
                    Movement.RequestEnable();
                }

                return;
            }

            ExecuteContextAction(action, target);
        }

        /// <summary>
        /// Single entrypoint for running a chosen ContextAction. Left click and the context menu both route through
        /// here, so a left click behaves exactly like picking the top menu entry.
        /// </summary>
        private void ExecuteContextAction(ContextAction action, IInteractable target)
        {
            switch (action.InteractionType)
            {
                case InteractionType.MoveAndExecute:
                    StartInteraction(new PlayerAction(
                        action,
                        target,
                        ActionType.Default,
                        target.InteractionRate
                    ));

                    break;
                case InteractionType.ImmediatelyExecute:
                    action.Action();
                    break;
            }
        }

        /// <summary>
        /// Routes an interaction into one of two lanes.
        /// Lane 1: If a skill applies, the skill action owns the whole walk-and-interact loop and the manager does not pre-walk.
        /// Lane 2: The manager walks to the target and runs the ContextAction on arrival.
        /// This provides a single entrypoint to "Interact" despite 2 divergent workflows. Skills have a need to control movement
        /// while non-skill interactions require this manager to handle the movement.  
        /// </summary>
        private void StartInteraction(PlayerAction action)
        {
            CancelCurrentCommand();

            SkillSO skill = Skills.FindFirstApplicableSkill(action.Action.Verb, action.Target, Player);
            if (skill != null)
            {
                StartSkillAction(skill, action.Action.Verb, action.Target);
            }
            else
            {
                WalkToAndExecute(action);
            }
        }

        private void StartSkillAction(SkillSO skill, InteractionVerbSO verb, IInteractable target)
        {
            ActiveSkill = skill;
            ActiveAction = ActiveSkill.CreateAction(verb, target, Player);
            ActiveAction.OnCompletedOrCancelled += HandleActionComplete;
            GlobalGameTicker.Instance.RegisterTickable(ActiveAction);
            OnActiveActionChanged?.Invoke(ActiveAction);
            ActiveAction.Start();
        }

        private void WalkToAndExecute(PlayerAction action)
        {
            QueuedAction = action;
            if (Movement.CalculatePath(action.Target.WorldPosition) > 0)
            {
                Movement.RequestEnable();
                Movement.OnMovementCompleted += HandleMovementCompleted;
            }
            else
            {
                ExecuteQueuedAction();
            }
        }

        private void HandleMovementCompleted()
        {
            Movement.OnMovementCompleted -= HandleMovementCompleted;
            ExecuteQueuedAction();
        }

        private void ExecuteQueuedAction()
        {
            PlayerAction action = QueuedAction;
            QueuedAction = null;

            if (action != null && RunsContextActionOnArrival(action.Target))
            {
                action.Action.Action();
            }
        }

        /// <summary>
        /// Whether a target's ContextAction is safe to run when the player arrives at it. Currently only ground items qualify.
        /// Resource delegates are the raw gather roll, which would grant resources without a tool, and the NPC
        /// attack delegate re-raises a PlayerClickEvent.
        /// </summary>
        private static bool RunsContextActionOnArrival(IInteractable target)
        {
            return target is GroundItem;
        }

        /// <summary>
        /// Drops whatever the player was doing: a pending walk-to-ContextAction and/or the active skill action.
        /// Cancelling the active action raises its OnCompletedOrCancelled, so teardown happens in HandleActionComplete.
        /// </summary>
        private void CancelCurrentCommand()
        {
            Movement.OnMovementCompleted -= HandleMovementCompleted;
            QueuedAction = null;
            ActiveAction?.Cancel();
        }

        /// <summary>
        /// Tears down the active skill action: unsubscribes, unregisters it from the ticker, stops movement and clears
        /// the active skill. Every termination path (depletion, internal cancel, external cancel) funnels here, so
        /// repeat calls are no-ops. The action stays ignorant of the ticker and movement, so this manager owns cleanup.
        /// </summary>
        private void HandleActionComplete(bool success)
        {
            if (ActiveAction == null) return;

            ISkillAction action = ActiveAction;
            ActiveAction = null;
            action.OnCompletedOrCancelled -= HandleActionComplete;
            GlobalGameTicker.Instance.UnregisterTickable(action);
            Movement.RequestDisable();
            ActiveSkill = null;
            OnActiveActionChanged?.Invoke(null);
        }

        /// <summary>
        /// Returns the first context menu entry, or false if it is Walk Here.
        /// </summary>
        private bool TryGetLeftClickAction(IInteractable[] interactables, out ContextAction action,
            out IInteractable target)
        {
            ContextMenuEntry entry = ContextMenuEntries.Build(interactables)[0];
            action = entry.Action;
            target = entry.Interactable;

            return entry.Type == ContextMenuEntry.EntryType.Interactable;
        }

        [Serializable]
        public class PlayerAction
        {
            public ContextAction Action;
            public IInteractable Target;
            public ActionType Type;
            public int Rate;

            public PlayerAction(ContextAction action, IInteractable target, ActionType type, int rate)
            {
                Action = action;
                Target = target;
                Type = type;
                Rate = rate;
            }
        }
    }
}
