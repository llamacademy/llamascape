using System;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Skills.Events;
using LlamAcademy.LlamaScape.Ticker;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace LlamAcademy.LlamaScape.Player.Skills
{
    public abstract class SkillSO : ScriptableObject
    {
        [CreateProperty]
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public int CurrentExperience { get; private set; }
        
        public int RemainingExperienceToLevel => NextLevelExperience - CurrentExperience;

        // Using a stored value instead of computed so we can bind it
        [field: SerializeField] public float PercentageToNextLevel { get; private set; }
        [field: SerializeField] public int NextLevelExperience { get; protected set; } = INITIAL_EXPERIENCE;
        [field: SerializeField] public int CurrentLevel { get; protected set; } = 1;
        [SerializeField] protected InteractionVerbSO[] Verbs;
        public const int MAX_LEVEL = 99;
        public const int MAX_EXPERIENCE = 200_000_000;
        private const int INITIAL_EXPERIENCE = 83;
        private const float EULERS_CONSTANT = 0.5772156f;

        // Skills opt in to being usable by overriding these. The defaults keep not-yet-built skills compiling and
        // simply never selected by PlayerInteractionManager.
        public virtual ISkillAction CreateAction(InteractionVerbSO verb, IInteractable target, Player player) => null;
        public virtual bool CanUse(IInteractable interactable, Player player) => false;

        public bool Handles(InteractionVerbSO verb)
        {
            return verb != null && Verbs != null && Array.IndexOf(Verbs, verb) >= 0;
        }

        public void GrantExperience(int amount)
        {
            if (CurrentExperience == MAX_EXPERIENCE) return;

            CurrentExperience = Mathf.Clamp(CurrentExperience + amount, CurrentExperience, MAX_EXPERIENCE);

            bool leveledUp = false;
            int previousLevel = CurrentLevel;
            while (CurrentExperience >= NextLevelExperience && CurrentLevel < MAX_LEVEL)
            {
                CurrentLevel++;
                NextLevelExperience = CalculateLevelExperience(CurrentLevel + 1);
                leveledUp = true;
            }

            PercentageToNextLevel = 1 - RemainingExperienceToLevel / (NextLevelExperience - (float)CalculateLevelExperience(CurrentLevel));

            if (leveledUp)
            {
                Bus<SkillLevelUpEvent>.Raise(new SkillLevelUpEvent(this, CurrentLevel, previousLevel));
            }

            Bus<ExperienceGainedEvent>.Raise(new ExperienceGainedEvent(this, amount));
        }
        
        protected static int CalculateLevelExperience(int level)
        {
            // https://oldschool.runescape.wiki/w/Skills
            // Using approximation for experience since using the summation formula there results in potentially being off by 1 on each level
            // resulting in being off by more than 1. Assuming this has to do with precision loss in RuneScript?
            int L = level;
            float y = EULERS_CONSTANT;

            if (level == 0)
            {
                return 0;
            }

            // approximation formula: L^2 / 8 - (9 / 40)L + 75((2^(L/7) - 2^(1/7)/(2^1/7) - 1) - y
            return Mathf.FloorToInt(
                Mathf.Pow(L, 2) / 8f - 9f / 40f * L
                + 75 * (
                    (Mathf.Pow(2, L / 7f) - Mathf.Pow(2, 1f / 7f))
                    / (Mathf.Pow(2, 1f / 7f) - 1)
                ) - y);
        }
        
        // Abstract classes aren't currently natively supported, but creating custom converter groups to bind data **does** work!
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
        public static void RegisterConverters()
        {
            ConverterGroup group = new("Skill SO Converter");

            Gradient gradient = new()
            {
                colorKeys = new[]
                {
                    new GradientColorKey(Color.red, 0.1f),
                    new GradientColorKey(Color.yellow, 0.4f),
                    new GradientColorKey(Color.yellow, 0.6f),
                    new GradientColorKey(Color.yellow, 0.6f),
                    new GradientColorKey(Color.green, 0.9f)
                }
            };
            group.AddConverter((ref float floatValue) => new StyleColor(gradient.Evaluate(floatValue)));
            group.AddConverter((ref float floatValue) => new StyleLength(new Length(floatValue * 100, LengthUnit.Percent)));
            group.AddConverter((ref int intValue) => intValue.ToString("N0"));
            group.AddConverter((ref Sprite spriteValue) => new StyleBackground(spriteValue));

            ConverterGroups.RegisterConverterGroup(group);
        }
    }
}
