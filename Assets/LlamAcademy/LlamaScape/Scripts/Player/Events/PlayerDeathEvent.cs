using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct PlayerDeathEvent : IEvent
    {
        public Player Player { get; }

        public PlayerDeathEvent(Player player)
        {
            Player = player;
        }
    }
}
