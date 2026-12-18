using LlamAcademy.LlamaScape.Player.Skills;
using LlamAcademy.LlamaScape.Player.Skills.Events;
using LlamAcademy.LlamaScape.Ticker;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    [CreateAssetMenu(fileName = "Hitpoints", menuName = "Player/Hitpoints")]
    public class HitpointsSO : AbstractOrbStatSO
    {
        [SerializeField] private SkillSO HitpointsSkill;
        [field: SerializeField] public int AmountGainedPerRegeneration { get; private set; } = 1;

        public override int MaxValue => HitpointsSkill.CurrentLevel;

        public void Restore()
        {
            SetValue(MaxValue);
        }

        /// <summary>
        /// Returns the damage actually taken.
        /// </summary>
        public int TakeDamage(int damage)
        {
            int damageTaken = Mathf.Min(damage, Value);
            SetValue(Value - damageTaken);
            return damageTaken;
        }

        public void HandleLevelUp(SkillLevelUpEvent evt)
        {
            SetValue(Value + evt.NewLevel - evt.PreviousLevel);
        }

        private float TickRateProgress => Mathf.Clamp01((GlobalGameTicker.Instance.Tick - LastTick) / (float)TickRate);

        protected override void PreTick()
        {
            RegenerationProgress = Value > 0 && Value < MaxValue ? TickRateProgress : 0;
        }

        protected override void DoTick()
        {
            if (Value <= 0 || Value >= MaxValue) return;

            SetValue(Value + AmountGainedPerRegeneration);
        }
    }
}
