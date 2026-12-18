using System;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Skills;
using LlamAcademy.LlamaScape.UI;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.NPC
{
    public class AttackableNPC : MonoBehaviour, IAttackableTarget, IAttacker
    {
        [field: SerializeField] public int CurrentHealth { get; private set; }
        public int MaxHealth => Skills.Health.CurrentLevel;
        [field: SerializeField] public int InteractionRate { get; private set; } = 1;
        [field: SerializeField] public int Priority { get; private set; } = IInteractable.DEFAULT_PRIORITY;
        [field: SerializeField] public SkillsSO Skills { get; private set; }
        [field: SerializeField] public EnemyCombatStatBonuses CombatBonuses { get; private set; }
        [field: SerializeField] public NPCAttackSO Attack { get; private set; }
        public Vector3 WorldPosition => transform.position;
        public Transform Transform => transform;
        public Vector3 OverheadPosition => transform.position + Vector3.up * OverheadHeight;
        [SerializeField] protected InteractionVerbSO AttackVerb;
        [SerializeField] private int PostDeathDisableTicks = 3;
        [SerializeField] private int RespawnTicks = 50;
        [SerializeField] private float OverheadHeight = 1f;
        private Vector3 SpawnLocation;
        private Quaternion SpawnRotation;

        private bool IsDying;
        private MoveWithinArea IdleMovement;
        private RetaliationBehaviour Retaliation;

        public event Action OnDeath;

        /// <summary>
        /// First int is the damage, second is current hp
        /// </summary>
        public event Action<int, int> OnTakeDamage;

        protected ContextAction[] ContextActions;

        private void Awake()
        {
            SetupContextActions();
            IdleMovement = GetComponent<MoveWithinArea>();
            Retaliation = GetComponent<RetaliationBehaviour>();
            SpawnLocation = transform.position;
            SpawnRotation = transform.rotation;
        }

        private void OnEnable()
        {
            CurrentHealth = MaxHealth;
            IsDying = false;

            if (IdleMovement != null)
            {
                IdleMovement.enabled = true;
            }

            if (Retaliation != null)
            {
                Retaliation.OnRetaliationEnded += HandleRetaliationEnded;
            }
        }

        private void OnDisable()
        {
            if (Retaliation != null)
            {
                Retaliation.OnRetaliationEnded -= HandleRetaliationEnded;
            }
        }

        public void Interact()
        {
            // Tell player that we clicked this unit, so it's the same as a left click.
            Bus<PlayerClickEvent>.Raise(new PlayerClickEvent(
                new IInteractable[] { this },
                Vector3.zero,
                transform.position,
                MouseButton.LeftMouse
            ));
        }

        protected virtual void SetupContextActions()
        {
            ContextActions = new ContextAction[]
            {
                new($"Attack {UIUtils.Highlight(name)}", Interact,
                    InteractionType.MoveAndExecute, ContextAction.DEFAULT_WALK_PRIORITY + 1, AttackVerb),
                GetExamineContextAction(),
            };
        }

        protected virtual ContextAction GetExamineContextAction()
        {
            return new ContextAction($"Examine {UIUtils.Highlight(name)}",
                () => Debug.Log("An NPC."),
                InteractionType.ImmediatelyExecute, ContextAction.DEFAULT_CANCEL_PRIORITY + 1);
        }

        public ContextAction[] GetContextActions()
        {
            return ContextActions;
        }

        public int TakeDamage(int damage, IAttacker attacker)
        {
            int damageTaken = CurrentHealth - Mathf.Clamp(CurrentHealth - damage, 0, CurrentHealth);
            CurrentHealth -= damageTaken;

            OnTakeDamage?.Invoke(damageTaken, CurrentHealth);
            Bus<DamageEvent>.Raise(new DamageEvent(this, damageTaken));
            if (CurrentHealth == 0 && !IsDying)
            {
                IsDying = true;
                StopAllBehaviors();
                OnDeath?.Invoke();
                GlobalGameTicker.Instance.RegisterDelayedAction(PostDeathDisableTicks, DelayedDisable);
            }
            else if (!IsDying)
            {
                StartRetaliating(attacker);
            }

            return damageTaken;
        }

        private void StartRetaliating(IAttacker attacker)
        {
            if (attacker == null || Attack == null || Retaliation == null || Retaliation.enabled
                || (attacker is IDamageable damageable && damageable.CurrentHealth == 0)) return;

            Retaliation.SetAttacker(attacker);
            if (Retaliation.CurrentAttacker == null) return;

            if (IdleMovement != null)
            {
                IdleMovement.enabled = false;
            }

            Retaliation.enabled = true;
        }

        private void HandleRetaliationEnded()
        {
            Retaliation.enabled = false;

            if (IdleMovement != null && !IsDying)
            {
                IdleMovement.enabled = true;
            }
        }

        private void StopAllBehaviors()
        {
            // If this starts getting out of hand maybe we move to a FSM or BT.
            if (IdleMovement != null)
            {
                IdleMovement.enabled = false;
            }

            if (Retaliation != null && Retaliation.enabled)
            {
                Retaliation.StopRetaliating();
            }
        }

        private void DelayedDisable()
        {
            foreach (ITickable tickable in GetComponentsInChildren<ITickable>())
            {
                GlobalGameTicker.Instance.UnregisterTickable(tickable);
            }

            gameObject.SetActive(false);
            SpawnLoot();
            GlobalGameTicker.Instance.RegisterDelayedAction(RespawnTicks, DoReEnable);
        }

        private void SpawnLoot()
        {
            // TODO: Spawn the loot 🧠
        }

        private void DoReEnable()
        {
            // It's technically possible that this object is destroyed and GlobalGameTicker still has a reference here.
            if (this == null) return;

            transform.position = SpawnLocation;
            transform.rotation = SpawnRotation;
            gameObject.SetActive(true);
        }
    }
}
