using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Events
{
    public readonly struct MoveableDeathEvent : IEvent
    {
        public IMoveable Moveable { get; }

        public MoveableDeathEvent(IMoveable moveable)
        {
            Moveable = moveable;
        }
    }
}
