using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.UI;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct UICommandIssuedEvent : IEvent
    {
        /// <summary>
        /// The Interactable that was right clicked / actioned upon.
        /// If a UI element was the source, this will be null.
        /// </summary>
        public IInteractable Interactable { get; }

        /// <summary>
        /// The ItemSO that was right clicked / actioned upon.
        /// If a non-UI element was the source, this will be null.
        /// </summary>
        public ItemSO Item { get; }

        public ContextAction Action { get; }

        public UICommandIssuedEvent(IInteractable interactable, ContextAction action)
        {
            Interactable = interactable;
            Item = null;
            Action = action;
        }

        public UICommandIssuedEvent(ItemSO item, ContextAction action)
        {
            Interactable = null;
            Item = item;
            Action = action;
        }
    }
}
