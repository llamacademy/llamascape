using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct HoverTargetChangedEvent : IEvent
    {
        /// <summary>
        /// The Interactables under the mouse, sorted by Interactable priority.
        /// </summary>
        public IInteractable[] Interactables { get; }

        /// <summary>
        /// False when the mouse is over the UI or nothing clickable.
        /// </summary>
        public bool IsOverWorld { get; }

        public HoverTargetChangedEvent(IInteractable[] interactables, bool isOverWorld)
        {
            Interactables = interactables;
            IsOverWorld = isOverWorld;
        }
    }
}
