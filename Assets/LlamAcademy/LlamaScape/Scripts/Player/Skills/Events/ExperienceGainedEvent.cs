using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Player.Skills.Events
{
    public readonly struct ExperienceGainedEvent : IEvent
    {
        public SkillSO Skill { get; }
        public int Amount { get; }

        public ExperienceGainedEvent(SkillSO skill, int amount)
        {
            Skill = skill;
            Amount = amount;
        }
    }
}
