namespace LlamAcademy.LlamaScape.Combat
{
    public readonly struct CombatRolls
    {
        public int MaxHit { get; }
        public int AttackRoll { get; }
        public int DefenseRoll { get; }
        public float HitChance { get; }

        public CombatRolls(int maxHit, int attackRoll, int defenseRoll, float hitChance)
        {
            MaxHit = maxHit;
            AttackRoll = attackRoll;
            DefenseRoll = defenseRoll;
            HitChance = hitChance;
        }
    }
}
