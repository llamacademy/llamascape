using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct ContextMenuToggledEvent : IEvent
    {
        public bool IsOpen { get; }

        public ContextMenuToggledEvent(bool isOpen)
        {
            IsOpen = isOpen;
        }
    }
}
