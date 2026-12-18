using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player;

namespace LlamAcademy.LlamaScape.Combat
{
    /// <summary>
    /// A snapshot of a ranged attacker's offensive stats at the moment of an attack.
    /// </summary>
    public readonly struct RangedAttacker
    {
        public int RangedLevel { get; }
        public int RangedAttackBonus { get; }
        public int RangedStrengthBonus { get; }
        public RangedAttackType AttackType { get; }

        public RangedAttacker(int rangedLevel, int rangedAttackBonus, int rangedStrengthBonus,
            RangedAttackType attackType)
        {
            RangedLevel = rangedLevel;
            RangedAttackBonus = rangedAttackBonus;
            RangedStrengthBonus = rangedStrengthBonus;
            AttackType = attackType;
        }

        public static RangedAttacker FromPlayer(PlayerContextSO context)
        {
            WornEquipmentSO equipment = context.WornEquipment;
            RangedAttackType attackType = equipment.GetRangedAttackType();

            return new RangedAttacker(
                context.Skills.Ranged.CurrentLevel,
                equipment.GetAttackBonus(attackType),
                equipment.GetRangedStrengthBonus(),
                attackType);
        }
    }
}
