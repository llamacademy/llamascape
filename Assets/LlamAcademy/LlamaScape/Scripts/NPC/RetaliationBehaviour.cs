using System;
using LlamAcademy.LlamaScape.Combat;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Ticker;
using Unity.Mathematics;
using UnityEngine;

namespace LlamAcademy.LlamaScape.NPC
{
    // In a multiplayer game we'd probably want to keep track of everyone who's attacked us and swap between them.
    // In most OSRS cases the first attacker is who we retaliate against until they die, so this works for most cases.
    // Especially without multiplayer.
    [RequireComponent(typeof(AttackableNPC), typeof(PathMover), typeof(LookAt))]
    public class RetaliationBehaviour : AbstractTickable
    {
        [SerializeField] private int MaxChaseDistance = 10;

        public IAttacker CurrentAttacker { get; private set; }

        public int NextAttackTick { get; private set; }

        public event Action OnRetaliationEnded;
        public event Action OnAttackPerformed;

        private Player.Player TargetPlayer;
        private AttackableNPC NPC;
        private PathMover Movement;
        private LookAt LookAt;
        private CombatPositioning Positioning;
        private int2 SpawnTile;

        private void Awake()
        {
            NPC = GetComponent<AttackableNPC>();
            Movement = GetComponent<PathMover>();
            LookAt = GetComponent<LookAt>();
            SpawnTile = Movement.ConvertWorldPositionToGridPosition(transform.position);
        }

        private void OnEnable()
        {
            if (CurrentAttacker == null)
            {
                Debug.LogWarning("Retaliation Behaviour enabled without first calling SetAttacker. This will likely not work.");
            }

            GlobalGameTicker.Instance.RegisterTickable(this);
        }

        private void OnDisable()
        {
            ClearAttacker();
            Movement.CancelFollowingTarget();
            LookAt.ClearLookTarget();
            
            if (GlobalGameTicker.Instance != null)
            {
                GlobalGameTicker.Instance.UnregisterTickable(this);
            }
        }

        public void SetAttacker(IAttacker attacker)
        {
            ClearAttacker();

            if (attacker is not Player.Player player)
            {
                Debug.LogWarning("Attacker is not the player. Unable to retaliate.");
                return;
            }

            CurrentAttacker = attacker;
            TargetPlayer = player;
            TargetPlayer.OnTakeDamage += HandleAttackerDamage;
            Positioning = new CombatPositioning(Movement, TargetPlayer.Transform);
        }

        public void StopRetaliating()
        {
            Positioning?.StopClosingIn();
            OnRetaliationEnded?.Invoke();
        }

        private void ClearAttacker()
        {
            if (TargetPlayer != null)
            {
                TargetPlayer.OnTakeDamage -= HandleAttackerDamage;
            }

            CurrentAttacker = null;
            TargetPlayer = null;
            Positioning = null;
        }

        private void HandleAttackerDamage(int damage, int currentHp)
        {
            if (currentHp <= 0)
            {
                StopRetaliating();
            }
        }

        protected override void DoTick()
        {
            if (TargetPlayer == null) return;

            if (IsBeyondChaseDistance())
            {
                StopRetaliating();
                return;
            }

            LookAt.SetLookTarget(TargetPlayer.Transform);

            if (!Positioning.IsInAttackRange(NPC.Attack.AttackRange))
            {
                if (!Positioning.IsClosingIn)
                {
                    Positioning.CloseIn();
                }

                return;
            }

            if (Positioning.IsClosingIn)
            {
                Positioning.StopClosingIn();
            }

            if (NextAttackTick <= GlobalGameTicker.Instance.Tick)
            {
                DoAttack();
            }
        }

        /// <summary>
        /// Melee lands immediately. Ranged and Magic land with the projectile.
        /// </summary>
        private void DoAttack()
        {
            NPCAttackSO attack = NPC.Attack;
            NPCAttacker attacker = NPCAttacker.FromNPC(NPC);
            PlayerDefender defender = PlayerDefender.FromPlayer(TargetPlayer.Context);
            int damage = DamageResolver.Resolve(CombatFormula.NPCVersusPlayer(attacker, defender));

            NextAttackTick = GlobalGameTicker.Instance.Tick + attack.AttackSpeed;
            OnAttackPerformed?.Invoke();

            if (attack.CombatStyle == CombatStyle.Melee)
            {
                TargetPlayer.TakeDamage(damage, NPC);
            }
            else
            {
                Projectile.Fire(
                    attack.Projectile, 
                    attack.ProjectileMoveSpeed, 
                    transform.position, 
                    TargetPlayer, 
                    NPC,
                    damage,
                    false
                );
            }
        }

        private bool IsBeyondChaseDistance()
        {
            int2 distanceFromSpawn = math.abs(TargetPlayer.Movement.CurrentTile - SpawnTile);
            return math.cmax(distanceFromSpawn) > MaxChaseDistance;
        }
    }
}
