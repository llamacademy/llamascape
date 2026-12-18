using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player;

namespace LlamAcademy.LlamaScape.Combat
{
    /// <summary>
    /// The player's defensive levels and equipment bonuses.
    /// </summary>
    public readonly struct PlayerDefender
    {
        public int DefenseLevel { get; }
        public int MagicLevel { get; }
        public int StabDefense { get; }
        public int SlashDefense { get; }
        public int CrushDefense { get; }
        public int RangedDefense { get; }
        public int MagicDefense { get; }

        public PlayerDefender(int defenseLevel, int magicLevel, int stabDefense, int slashDefense, int crushDefense,
            int rangedDefense, int magicDefense)
        {
            DefenseLevel = defenseLevel;
            MagicLevel = magicLevel;
            StabDefense = stabDefense;
            SlashDefense = slashDefense;
            CrushDefense = crushDefense;
            RangedDefense = rangedDefense;
            MagicDefense = magicDefense;
        }

        public static PlayerDefender FromPlayer(PlayerContextSO context)
        {
            WornEquipmentSO equipment = context.WornEquipment;

            return new PlayerDefender(
                context.Skills.Defense.CurrentLevel,
                context.Skills.Magic.CurrentLevel,
                equipment.GetDefenseBonus(MeleeAttackType.Stab),
                equipment.GetDefenseBonus(MeleeAttackType.Slash),
                equipment.GetDefenseBonus(MeleeAttackType.Crush),
                equipment.GetRangedDefenseBonus(),
                equipment.GetMagicDefenseBonus());
        }
    }
}
