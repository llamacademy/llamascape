using LlamAcademy.LlamaScape.Items;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    /// <summary>
    /// Base for gathering skills (Woodcutting, Mining, Fishing, ...). Holds the static capability data
    /// (required tools) and answers <see cref="SkillSO.CanUse(IInteractable, Player)"/>; the transient
    /// interaction lives in <see cref="ISkillAction"/> created per use. Concrete skills only supply
    /// <see cref="SkillSO.CreateAction"/>.
    /// </summary>
    public abstract class GatherSkillSO<T> : SkillSO where T : IInteractable
    {
        [SerializeField] protected ItemTypeSO[] RequiredItems;

        public override bool CanUse(IInteractable interactable, Player player)
        {
            return interactable is T && HasRequiredItems(player);
        }

        protected bool HasRequiredItems(Player player)
        {
            return player.Context.WornEquipment.HasRequiredItems(RequiredItems)
                   || player.Context.Inventory.HasRequiredItems(RequiredItems);
        }

        /// <summary>
        /// The animation of the first required item, worn or carried, that has one. Null when none do.
        /// </summary>
        public string GetToolAnimationParameter(Player player)
        {
            foreach (ItemTypeSO itemType in RequiredItems)
            {
                ItemSO tool = player.Context.WornEquipment.GetItemOfType(itemType);
                if (tool == null)
                {
                    tool = player.Context.Inventory.GetItemOfType(itemType);
                }

                if (tool != null && !string.IsNullOrEmpty(tool.ToolAnimationParameter))
                {
                    return tool.ToolAnimationParameter;
                }
            }

            return null;
        }
    }
}
