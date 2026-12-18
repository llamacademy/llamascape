namespace LlamAcademy.LlamaScape.Ticker
{
    public interface ITickable
    {
        public int Priority { get; }
        public void Tick();

        public const int NPC_ACTION = 0;
        public const int MOVEMENT_PRIORITY = 1;
        public const int ACTION_PRIORITY = 2;
    }
}
