using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Items;

namespace LlamAcademy.LlamaScape.Combat
{
    /// <summary>
    /// A snapshot of a defender's defence level and bonuses at the moment of an attack.
    /// </summary>
    public readonly struct DefenderStats
    {
        public int DefenseLevel { get; }
        public int StabDefense { get; }
        public int SlashDefense { get; }
        public int CrushDefense { get; }
        public int LightRangedDefense { get; }
        public int StandardRangedDefense { get; }
        public int HeavyRangedDefense { get; }

        public DefenderStats(int defenseLevel, int stabDefense, int slashDefense, int crushDefense,
            int lightRangedDefense, int standardRangedDefense, int heavyRangedDefense)
        {
            DefenseLevel = defenseLevel;
            StabDefense = stabDefense;
            SlashDefense = slashDefense;
            CrushDefense = crushDefense;
            LightRangedDefense = lightRangedDefense;
            StandardRangedDefense = standardRangedDefense;
            HeavyRangedDefense = heavyRangedDefense;
        }

        public static DefenderStats FromTarget(IAttackableTarget target)
        {
            EnemyCombatStatBonuses bonuses = target.CombatBonuses;

            return new DefenderStats(
                target.Skills.Defense.CurrentLevel,
                bonuses.StabDefense,
                bonuses.SlashDefense,
                bonuses.CrushDefense,
                bonuses.LightRangedDefense,
                bonuses.StandardRangedDefense,
                bonuses.HeavyRangedDefense);
        }
    }
}
