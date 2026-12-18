using System;

namespace LlamAcademy.LlamaScape.Combat
{
    public static class CombatFormula
    {
        /// <summary>
        /// OSRS melee accuracy and max hit. Referenced: https://oldschool.runescape.wiki/w/Damage_per_second/Melee.
        /// </summary>
        public static CombatRolls Melee(MeleeAttacker attacker, DefenderStats defender)
        {
            int effectiveStrengthLevel = attacker.StrengthLevel * 1 // TODO: include prayer modifiers
                                         + 0 // TODO: replace 0 with attack style modifier
                                         + 8;
            // TODO: other bonuses like slayer, salve amulet, etc...
            int maxHit = (effectiveStrengthLevel * (attacker.StrengthBonus + 64) + 320) / 640;

            int effectiveAttackLevel = attacker.AttackLevel * 1 // TODO: include prayer modifiers
                                       + 8;
            // TODO any gear bonuses like void or salve
            int attackRoll = effectiveAttackLevel * (attacker.AttackBonus + 64);

            int defenseRoll = (defender.DefenseLevel + 9) * (DefenceBonusAgainst(attacker.AttackType, defender) + 64);
            return new CombatRolls(maxHit, attackRoll, defenseRoll, HitChance(attackRoll, defenseRoll));
        }

        /// <summary>
        /// OSRS ranged accuracy and max hit. Referenced: https://oldschool.runescape.wiki/w/Damage_per_second/Ranged.
        /// </summary>
        public static CombatRolls Ranged(RangedAttacker attacker, DefenderStats defender)
        {
            int effectiveRangedStrength = attacker.RangedLevel * 1 // TODO: include prayer modifiers
                                          + 0 // TODO: replace 0 with attack style modifier
                                          + 8;
            // TODO: void, bonus damage from bolts / zcb special
            int maxHit = (effectiveRangedStrength * (attacker.RangedStrengthBonus + 64) + 320) / 640;

            int effectiveRangedAttack = attacker.RangedLevel * 1 // TODO: include prayer modifiers
                                        + 0 // TODO: replace 0 with attack style modifier
                                        + 8;
            // TODO: gear bonuses like void or slayer helm; twisted bow has a different roll
            int attackRoll = effectiveRangedAttack * (attacker.RangedAttackBonus + 64);

            int defenseRoll = (defender.DefenseLevel + 9) * (DefenceBonusAgainst(attacker.AttackType, defender) + 64);
            return new CombatRolls(maxHit, attackRoll, defenseRoll, HitChance(attackRoll, defenseRoll));
        }

        /// <summary>
        /// OSRS NPC accuracy against the player. Referenced: https://oldschool.runescape.wiki/w/Damage_per_second/Melee.
        /// </summary>
        public static CombatRolls NPCVersusPlayer(NPCAttacker attacker, PlayerDefender defender)
        {
            int attackRoll = (attacker.AttackLevel + 9) * (attacker.AttackBonus + 64);

            int defenseRoll = PlayerEffectiveDefenceLevel(attacker.CombatStyle, defender)
                              * (DefenceBonusAgainst(attacker, defender) + 64);
            return new CombatRolls(attacker.MaxHit, attackRoll, defenseRoll, HitChance(attackRoll, defenseRoll));
        }

        /// <summary>
        /// Magic is defended with 70% Magic and 30% Defence. Melee and Ranged use Defence only.
        /// Referenced: https://oldschool.runescape.wiki/w/Magic#Magic_accuracy.
        /// </summary>
        private static int PlayerEffectiveDefenceLevel(CombatStyle incomingStyle, PlayerDefender defender)
        {
            if (incomingStyle == CombatStyle.Magic)
            {
                return defender.MagicLevel * 1 * 7 / 10 // TODO: include prayer modifiers
                       + defender.DefenseLevel * 1 * 3 / 10 // TODO: include prayer modifiers
                       + 8;
            }

            return defender.DefenseLevel * 1 // TODO: include prayer modifiers
                   + 8;
        }

        private static int DefenceBonusAgainst(NPCAttacker attacker, PlayerDefender defender)
        {
            switch (attacker.CombatStyle)
            {
                case CombatStyle.Ranged:
                    return defender.RangedDefense;
                case CombatStyle.Magic:
                    return defender.MagicDefense;
            }

            switch (attacker.MeleeAttackType)
            {
                case MeleeAttackType.Stab:
                    return defender.StabDefense;
                case MeleeAttackType.Slash:
                    return defender.SlashDefense;
                case MeleeAttackType.Crush:
                    return defender.CrushDefense;
                default:
                    return 0;
            }
        }

        private static int DefenceBonusAgainst(MeleeAttackType attackType, DefenderStats defender)
        {
            switch (attackType)
            {
                case MeleeAttackType.Stab:
                    return defender.StabDefense;
                case MeleeAttackType.Slash:
                    return defender.SlashDefense;
                case MeleeAttackType.Crush:
                    return defender.CrushDefense;
                default:
                    return 0;
            }
        }

        private static int DefenceBonusAgainst(RangedAttackType attackType, DefenderStats defender)
        {
            switch (attackType)
            {
                case RangedAttackType.Light:
                    return defender.LightRangedDefense;
                case RangedAttackType.Standard:
                    return defender.StandardRangedDefense;
                case RangedAttackType.Heavy:
                    return defender.HeavyRangedDefense;
                default:
                    throw new ArgumentOutOfRangeException(nameof(attackType), attackType, null);
            }
        }

        /// <summary>
        /// The OSRS chance that an attack roll beats a defence roll, from 0 to 1.
        /// </summary>
        private static float HitChance(int attackRoll, int defenseRoll)
        {
            if (attackRoll > defenseRoll)
            {
                return 1 - (defenseRoll + 2) / (2f * (attackRoll + 1));
            }

            return attackRoll / (2f * (defenseRoll + 1));
        }
    }
}
