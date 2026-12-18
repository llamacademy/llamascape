using System;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.Player.Skills.Events;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    public class Player : MonoBehaviour, IAttacker, IDamageable
    {
        [field: SerializeField] public PlayerContextSO Context { get; private set; }
        [field: SerializeField] public PathMover Movement { get; private set; }
        [field: SerializeField] public LookAt LookAt { get; private set; }
        [field: SerializeField] public PlayerAnimator Animator { get; private set; }
        [SerializeField] private int RespawnDelayTicks = 8;
        [SerializeField] private float OverheadHeight = 1f;

        /// <summary>
        /// The first game tick on which the player may attack again. Persists across actions so re-clicking a
        /// target can't skip the weapon's attack speed.
        /// </summary>
        public int NextAttackTick { get; set; }

        public Transform Transform => transform;
        public int CurrentHealth => Context.Hitpoints.Value;
        public int MaxHealth => Context.Hitpoints.MaxValue;
        public Vector3 OverheadPosition => transform.position + Vector3.up * OverheadHeight;
        public bool IsDead { get; private set; }

        /// <summary>
        /// First int is the damage, second is current hp
        /// </summary>
        public event Action<int, int> OnTakeDamage;

        private Vector3 SpawnPosition;

        private void Awake()
        {
            if (Movement == null)
            {
                Movement = GetComponent<PathMover>();
            }

            if (LookAt == null)
            {
                LookAt = GetComponent<LookAt>();
            }

            if (Animator == null)
            {
                Animator = GetComponentInChildren<PlayerAnimator>();
            }

            SpawnPosition = transform.position;
            Context.Hitpoints.Restore();
        }

        private void OnEnable()
        {
            Bus<SkillLevelUpEvent>.OnEvent += HandleSkillLevelUp;
            GlobalGameTicker.Instance.RegisterTickable(Context.Hitpoints);
        }

        private void OnDisable()
        {
            Bus<SkillLevelUpEvent>.OnEvent -= HandleSkillLevelUp;
            if (GlobalGameTicker.Instance != null)
            {
                GlobalGameTicker.Instance.UnregisterTickable(Context.Hitpoints);
            }
        }

        private void HandleSkillLevelUp(SkillLevelUpEvent evt)
        {
            if (evt.Skill != Context.Skills.Health) return;

            Context.Hitpoints.HandleLevelUp(evt);
        }

        public int TakeDamage(int damage, IAttacker attacker)
        {
            if (IsDead) return 0;

            int damageTaken = Context.Hitpoints.TakeDamage(damage);

            OnTakeDamage?.Invoke(damageTaken, CurrentHealth);
            Bus<DamageEvent>.Raise(new DamageEvent(this, damageTaken));
            if (CurrentHealth == 0)
            {
                Die();
            }

            return damageTaken;
        }

        private void Die()
        {
            IsDead = true;
            Bus<PlayerDeathEvent>.Raise(new PlayerDeathEvent(this));
            GlobalGameTicker.Instance.RegisterDelayedAction(RespawnDelayTicks, Respawn);
        }

        private void Respawn()
        {
            Bus<PlayerRespawnEvent>.Raise(new PlayerRespawnEvent(this));
            Movement.Teleport(SpawnPosition);
            Context.Hitpoints.Restore();
            IsDead = false;
            
            // TODO: actual death stuff besides just moving?
        }
    }
}
