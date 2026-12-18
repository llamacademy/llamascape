using System;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;

namespace LlamAcademy.LlamaScape.EventBus
{
    public abstract class AbstractTickableSO : ScriptableObject, ITickable
    {
        [SerializeField] protected int TickRate = 1;
        [field: SerializeField] public int Priority { get; private set; } = ITickable.ACTION_PRIORITY;
        protected int LastTick;
        public event Action OnTick;

        protected virtual void OnEnable()
        {
            LastTick = 0;
        }

        public void Tick()
        {
            PreTick();
            
            if (ShouldTick())
            {
                DoTick();
                LastTick = GlobalGameTicker.Instance.Tick;
            }
        }

        /// <summary>
        /// Called before ShouldTick(), every Tick.
        /// Does nothing by default.
        /// </summary>
        protected virtual void PreTick()
        {
        }

        protected abstract void DoTick();

        protected virtual bool ShouldTick() => LastTick + TickRate <= GlobalGameTicker.Instance.Tick;

        protected void RaiseTickEvent()
        {
            OnTick?.Invoke();
        }
    }
}
