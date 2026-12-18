using System;
using LlamAcademy.LlamaScape.World;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    [CreateAssetMenu(fileName = "Fishing Skill", menuName = "Skills/Fishing")]
    public class Fishing : GatherSkillSO<BaseFishingSpot>
    {
        public override ISkillAction CreateAction(InteractionVerbSO verb, IInteractable target, Player player)
        {
            throw new NotImplementedException();
        }
    }
}
