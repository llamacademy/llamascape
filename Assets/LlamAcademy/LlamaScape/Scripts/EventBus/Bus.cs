namespace LlamAcademy.LlamaScape.EventBus
{
    public static class Bus<T> where T : IEvent
    {
        public static void Raise(T evt)
        {
            OnEvent?.Invoke(evt);
        }

        public delegate void Event(T evt);

        public static event Event OnEvent;
    }
}
