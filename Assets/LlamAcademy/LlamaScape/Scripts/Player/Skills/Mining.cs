using System;
using LlamAcademy.LlamaScape.World;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    [CreateAssetMenu(fileName = "Mining Skill", menuName = "Skills/Mining")]
    public class Mining : GatherSkillSO<BaseOre>
    {
        public override ISkillAction CreateAction(InteractionVerbSO verb, IInteractable target, Player player)
        {
            throw new NotImplementedException();
        }
    }
}
