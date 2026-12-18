using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct EquipItemRequestEvent : IEvent
    {
        public ItemSO Item { get; }

        public EquipItemRequestEvent(ItemSO item)
        {
            Item = item;
        }
    }
}
