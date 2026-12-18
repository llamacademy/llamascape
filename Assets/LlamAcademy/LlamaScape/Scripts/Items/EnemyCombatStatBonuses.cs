namespace LlamAcademy.LlamaScape.Items
{
    [System.Serializable]
    public struct EnemyCombatStatBonuses
    {
        public int Attack;
        public int Strength;
        public int MagicAttack;
        public int MagicStrength;
        public int RangedAttack;
        public int RangedStrength;
        public int StabDefense;
        public int SlashDefense;
        public int CrushDefense;
        public int MagicDefense;
        public ElementalWeakness ElementalWeakness;
        public int LightRangedDefense;
        public int StandardRangedDefense;
        public int HeavyRangedDefense;
    }

    // TODO: add elemental magic stuff
    [System.Serializable]
    public class ElementalWeakness
    {
        public float Percentage;
    }

}
