using LlamAcademy.LlamaScape.World;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    [CreateAssetMenu(fileName = "Woodcutting Skill", menuName = "Skills/Woodcutting")]
    public class Woodcutting : GatherSkillSO<BaseTree>
    {
        public override ISkillAction CreateAction(InteractionVerbSO verb, IInteractable target, Player player)
        {
            return new WoodcuttingAction((BaseTree)target, player, this);
        }
    }
}
