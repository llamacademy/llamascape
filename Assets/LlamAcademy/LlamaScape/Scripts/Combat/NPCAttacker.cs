using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.NPC;
using LlamAcademy.LlamaScape.Player.Skills;

namespace LlamAcademy.LlamaScape.Combat
{
    /// <summary>
    /// An NPC's offensive stats for its current attack's <see cref="CombatStyle"/>.
    /// </summary>
    public readonly struct NPCAttacker
    {
        public int AttackLevel { get; }
        public int AttackBonus { get; }
        public int MaxHit { get; }
        public CombatStyle CombatStyle { get; }
        public MeleeAttackType MeleeAttackType { get; }

        public NPCAttacker(int attackLevel, int attackBonus, int maxHit, CombatStyle combatStyle,
            MeleeAttackType meleeAttackType)
        {
            AttackLevel = attackLevel;
            AttackBonus = attackBonus;
            MaxHit = maxHit;
            CombatStyle = combatStyle;
            MeleeAttackType = meleeAttackType;
        }

        public static NPCAttacker FromNPC(AttackableNPC npc)
        {
            NPCAttackSO attack = npc.Attack;
            SkillsSO skills = npc.Skills;
            EnemyCombatStatBonuses bonuses = npc.CombatBonuses;

            switch (attack.CombatStyle)
            {
                case CombatStyle.Ranged:
                    return new NPCAttacker(skills.Ranged.CurrentLevel, bonuses.RangedAttack, attack.MaxHit,
                        attack.CombatStyle, attack.MeleeAttackType);
                case CombatStyle.Magic:
                    return new NPCAttacker(skills.Magic.CurrentLevel, bonuses.MagicAttack, attack.MaxHit,
                        attack.CombatStyle, attack.MeleeAttackType);
                default:
                    return new NPCAttacker(skills.Attack.CurrentLevel, bonuses.Attack, attack.MaxHit,
                        attack.CombatStyle, attack.MeleeAttackType);
            }
        }
    }
}
