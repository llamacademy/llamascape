using LlamAcademy.LlamaScape.DamageSystem;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    public abstract class MeleeSkill : SkillSO
    {
        [field: SerializeField] public int AttackRange { get; private set; } = 1;

        public const int DAMAGE_EXP_MULTIPLIER = 4;

        public override bool CanUse(IInteractable interactable, Player player)
        {
            return interactable is IAttackableTarget;
        }

        public override ISkillAction CreateAction(InteractionVerbSO verb, IInteractable target, Player player)
        {
            return new MeleeCombatAction((IAttackableTarget)target, player, this);
        }
    }
}
