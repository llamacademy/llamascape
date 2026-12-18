using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct DropItemRequestEvent : IEvent
    {
        public ItemSO Item { get; }

        public DropItemRequestEvent(ItemSO item)
        {
            Item = item;
        }
    }
}
