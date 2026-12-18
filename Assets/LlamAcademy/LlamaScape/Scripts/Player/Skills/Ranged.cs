using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Items;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    [CreateAssetMenu(fileName = "Ranged Skill", menuName = "Skills/Ranged")]
    public class Ranged : SkillSO
    {
        [SerializeField] private ItemTypeSO[] RequiredItems;

        public const int DAMAGE_EXP_MULTIPLIER = 4;

        public override bool CanUse(IInteractable interactable, Player player)
        {
            return interactable is IAttackableTarget && player.Context.WornEquipment.HasRequiredItems(RequiredItems);
        }

        public override ISkillAction CreateAction(InteractionVerbSO verb, IInteractable target, Player player)
        {
            return new RangedCombatAction((IAttackableTarget)target, player, this);
        }
    }
}
