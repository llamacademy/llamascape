using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct UnequipItemRequestEvent : IEvent
    {
        public ItemSO Item { get; }

        public UnequipItemRequestEvent(ItemSO item)
        {
            Item = item;
        }
    }
}
