using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct PlayerRespawnEvent : IEvent
    {
        public Player Player { get; }

        public PlayerRespawnEvent(Player player)
        {
            Player = player;
        }
    }
}
