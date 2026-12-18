using LlamAcademy.LlamaScape.Combat;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    public class RangedCombatAction : CombatAction
    {
        public Ranged Skill { get; }

        private readonly WeaponSO Weapon;

        protected override int AttackRange => Weapon.AttackRange;

        public RangedCombatAction(IAttackableTarget target, Player player, Ranged skill) : base(target, player)
        {
            Skill = skill;
            Weapon = player.Context.WornEquipment.GetItemInSlot(EquipmentSlot.Weapon) as WeaponSO;
        }

        /// <summary>
        /// Fires one projectile. Experience is granted now, as the hit is rolled, and the damage lands when the
        /// projectile arrives. Firing the last of the ammo unequips it, which cancels the action.
        /// </summary>
        protected override void DoAttack()
        {
            ItemSO ammo = Player.Context.WornEquipment.GetItemInSlot(EquipmentSlot.Ammo);
            if (ammo == null || ammo.Count <= 0)
            {
                Cancel();
                return;
            }

            ammo.Consume(1); // TODO: Ava's device support

            RangedAttacker attacker = RangedAttacker.FromPlayer(Player.Context);
            DefenderStats defender = DefenderStats.FromTarget(Target);
            int damage = DamageResolver.Resolve(CombatFormula.Ranged(attacker, defender));

            Projectile.Fire(Weapon.RangedProjectile, Weapon.ProjectileMoveSpeed, Player.transform.position, Target,
                Player, damage);

            RaisePerformed();

            int maxDamage = Mathf.Min(damage, Target.CurrentHealth);
            if (maxDamage != 0)
            {
                Skill.GrantExperience(maxDamage * Ranged.DAMAGE_EXP_MULTIPLIER);
            }

            Player.NextAttackTick = GlobalGameTicker.Instance.Tick + Player.Context.WornEquipment.GetAttackSpeed();
        }
    }
}
