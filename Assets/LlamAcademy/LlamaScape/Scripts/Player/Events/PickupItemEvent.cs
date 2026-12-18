using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public struct PickupItemEvent : IEvent
    {
        public readonly ItemSO Item;

        public PickupItemEvent(ItemSO item)
        {
            Item = item;
        }
    }
}
