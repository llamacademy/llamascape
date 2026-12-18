using UnityEngine;

namespace LlamAcademy.LlamaScape.Ticker
{
    public abstract class AbstractTickable : MonoBehaviour, ITickable
    {
        [SerializeField] protected int TickRate = 1;
        [field: SerializeField] public int Priority { get; private set; } = ITickable.ACTION_PRIORITY;
        protected int LastTick;

        public void Tick()
        {
            if (ShouldTick())
            {
                DoTick();
                LastTick = GlobalGameTicker.Instance.Tick;
            }
        }

        protected abstract void DoTick();

        protected virtual bool ShouldTick() => LastTick + TickRate <= GlobalGameTicker.Instance.Tick;

    }
}
