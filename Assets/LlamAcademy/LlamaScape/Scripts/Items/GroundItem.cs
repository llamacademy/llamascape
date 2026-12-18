using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.UI;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Items
{
    [RequireComponent(typeof(Collider))]
    public class GroundItem : MonoBehaviour, IInteractable
    {
        public Vector3 WorldPosition => transform.position;
        public int InteractionRate { get; } = 1;
        public int Priority { get; } = 1;

        public ItemSO Item;

        public void Interact()
        {
            Bus<PickupItemEvent>.Raise(new PickupItemEvent(Instantiate(Item)));
            Destroy(gameObject);
        }

        public ContextAction[] GetContextActions()
        {
            return new ContextAction[]
            {
                new ($"Pick up {UIUtils.Highlight(Item.Name)}", Interact, InteractionType.MoveAndExecute, ContextAction.DEFAULT_WALK_PRIORITY + 1),
                new ($"Examine {UIUtils.Highlight(Item.Name)}", () => Debug.Log(Item.ExamineText), InteractionType.ImmediatelyExecute, ContextAction.DEFAULT_CANCEL_PRIORITY + 1)
            };
        }

    }
}
