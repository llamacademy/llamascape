using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Events
{
    public readonly struct MoveableSpawnEvent : IEvent
    {
        public IMoveable Moveable { get; }

        public MoveableSpawnEvent(IMoveable moveable)
        {
            Moveable = moveable;
        }
    }
}
