using LlamAcademy.LlamaScape.EventBus;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    /// <summary>
    /// A ticking player stat displayed as a minimap orb. <see cref="Value"/> is clamped to [0,MaxValue] and <see cref="Percent"/>
    /// is stored alongside it so it can be bound to the UI.
    /// </summary>
    public abstract class AbstractOrbStatSO : AbstractTickableSO
    {
        [field: SerializeField] public Sprite OrbSprite { get; private set; }
        [field: SerializeField] public int Value { get; private set; }
        [field: SerializeField] public int Percent { get; private set; }
        [field: SerializeField] public float RegenerationProgress { get; protected set; }

        public abstract int MaxValue { get; }

        /// <summary>
        /// Clamps the value to [0,MaxValue] and recomputes Percent.
        /// TODO: Overheal/overprayer
        /// </summary>
        protected void SetValue(int value)
        {
            Value = Mathf.Clamp(value, 0, MaxValue);
            Percent = MaxValue > 0 ? Mathf.FloorToInt(Value / (float)MaxValue * 100) : 0;
        }
    }
}
