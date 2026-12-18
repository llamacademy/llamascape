using UnityEngine;

namespace LlamAcademy.LlamaScape.Combat
{
    public static class DamageResolver
    {
        /// <summary>
        /// Returns the damage dealt: 0 on a miss, otherwise between 1 and <see cref="CombatRolls.MaxHit"/> inclusive.
        /// </summary>
        public static int Resolve(CombatRolls rolls)
        {
            if (Random.value < rolls.HitChance)
            {
                int hit = Random.Range(1, rolls.MaxHit + 1);
                // Debug.Log(
                //     $"HIT SUCCESS: damage: {hit}. Hit chance: {rolls.HitChance}. Attack Roll {rolls.AttackRoll} Defense Roll: {rolls.DefenseRoll}");
                return hit;
            }

            // Debug.Log(
            //     $"HIT FAIL: damage: 0. Hit chance: {rolls.HitChance}. Attack Roll {rolls.AttackRoll} Defense Roll: {rolls.DefenseRoll}");
            return 0;
        }
    }
}
