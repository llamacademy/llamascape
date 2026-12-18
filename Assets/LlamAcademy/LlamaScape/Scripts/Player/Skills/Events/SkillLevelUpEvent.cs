using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.Player.Skills.Events
{
    public readonly struct SkillLevelUpEvent : IEvent
    {
        public SkillSO Skill { get; }
        public int NewLevel { get; }
        public int PreviousLevel { get; } 

        public SkillLevelUpEvent(SkillSO skill, int newLevel, int previousLevel)
        {
            Skill = skill;
            NewLevel = newLevel;
            PreviousLevel = previousLevel;
        }
    }
}
