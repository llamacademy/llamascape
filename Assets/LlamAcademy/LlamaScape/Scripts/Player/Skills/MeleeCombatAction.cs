using LlamAcademy.LlamaScape.Combat;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Ticker;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    public class MeleeCombatAction : CombatAction
    {
        public MeleeSkill Skill { get; }

        protected override int AttackRange => Skill.AttackRange;

        public MeleeCombatAction(IAttackableTarget target, Player player, MeleeSkill skill) : base(target, player)
        {
            Skill = skill;
        }

        protected override void DoAttack()
        {
            MeleeAttacker attacker = MeleeAttacker.FromPlayer(Player.Context);
            DefenderStats defender = DefenderStats.FromTarget(Target);
            int damage = DamageResolver.Resolve(CombatFormula.Melee(attacker, defender));
            int actualDamageTaken = Target.TakeDamage(damage, Player);
            RaisePerformed();
            if (actualDamageTaken != 0)
            {
                Skill.GrantExperience(actualDamageTaken * MeleeSkill.DAMAGE_EXP_MULTIPLIER);
            }

            Player.NextAttackTick = GlobalGameTicker.Instance.Tick + Player.Context.WornEquipment.GetAttackSpeed();
        }
    }
}
