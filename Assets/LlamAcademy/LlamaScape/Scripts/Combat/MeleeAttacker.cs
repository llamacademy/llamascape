using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player;

namespace LlamAcademy.LlamaScape.Combat
{
    /// <summary>
    /// A snapshot of a melee attacker's offensive stats at the moment of an attack.
    /// Note that this should include any invisible boosts due to attack style.
    /// </summary>
    public readonly struct MeleeAttacker
    {
        public int AttackLevel { get; }
        public int StrengthLevel { get; }
        public int AttackBonus { get; }
        public int StrengthBonus { get; }
        public MeleeAttackType AttackType { get; }

        public MeleeAttacker(int attackLevel, int strengthLevel, int attackBonus, int strengthBonus,
            MeleeAttackType attackType)
        {
            AttackLevel = attackLevel;
            StrengthLevel = strengthLevel;
            AttackBonus = attackBonus;
            StrengthBonus = strengthBonus;
            AttackType = attackType;
        }

        public static MeleeAttacker FromPlayer(PlayerContextSO context)
        {
            WornEquipmentSO equipment = context.WornEquipment;
            MeleeAttackType attackType = equipment.GetMeleeAttackType();

            return new MeleeAttacker(
                context.Skills.Attack.CurrentLevel,
                context.Skills.Strength.CurrentLevel,
                equipment.GetAttackBonus(attackType),
                equipment.GetStrengthBonus(),
                attackType);
        }
    }
}
