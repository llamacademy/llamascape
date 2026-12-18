using LlamAcademy.LlamaScape.EventBus;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    [CreateAssetMenu(fileName = "Special Attack Energy", menuName = "Player/Special Attack Energy")]
    public class SpecialAttackEnergySO : AbstractTickableSO
    {
        [field: SerializeField] public int Value { get; private set; } = 100;
        [field: SerializeField] public int MaxValue { get; private set; } = 100;
        [field: SerializeField] public int AmountGainedPerRegeneration { get; private set; } = 10;

        protected override void DoTick()
        {
            Value = Mathf.Clamp(Value + AmountGainedPerRegeneration, Value, MaxValue);
        }
    }
}
