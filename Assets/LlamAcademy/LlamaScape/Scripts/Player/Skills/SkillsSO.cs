using System;
using System.Linq;
using System.Reflection;
using LlamAcademy.LlamaScape.Items;
using UnityEngine;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace LlamAcademy.LlamaScape.Player.Skills
{
    [CreateAssetMenu(fileName = "Skills", menuName = "Skills/Skills")]
    public class SkillsSO : ScriptableObject
    {
        [field: SerializeField] public SkillSO Health { get; private set; }
        [field: SerializeField] public SkillSO Attack { get; private set; }
        [field: SerializeField] public SkillSO Defense { get; private set; }
        [field: SerializeField] public SkillSO Strength { get; private set; }
        [field: SerializeField] public SkillSO Ranged { get; private set; }
        [field: SerializeField] public SkillSO Prayer { get; private set; }
        [field: SerializeField] public SkillSO Magic { get; private set; }
        [field: SerializeField] public SkillSO Runecrafting { get; private set; }
        [field: SerializeField] public SkillSO Construction { get; private set; }
        [field: SerializeField] public SkillSO Agility { get; private set; }
        [field: SerializeField] public SkillSO Herblore { get; private set; }
        [field: SerializeField] public SkillSO Thieving { get; private set; }
        [field: SerializeField] public SkillSO Crafting { get; private set; }
        [field: SerializeField] public SkillSO Fletching { get; private set; }
        [field: SerializeField] public SkillSO Slayer { get; private set; }
        [field: SerializeField] public SkillSO Hunter { get; private set; }
        [field: SerializeField] public SkillSO Mining { get; private set; }
        [field: SerializeField] public SkillSO Smithing { get; private set; }
        [field: SerializeField] public SkillSO Fishing { get; private set; }
        [field: SerializeField] public SkillSO Cooking { get; private set; }
        [field: SerializeField] public SkillSO Firemaking { get; private set; }
        [field: SerializeField] public SkillSO Woodcutting { get; private set; }
        [field: SerializeField] public SkillSO Farming { get; private set; }
        [field: SerializeField] public SkillSO Sailing { get; private set; }

        private SkillSO[] AllSkills;

        private void OnEnable()
        {
            AllSkills = new[]
            {
                Ranged, /*Magic,*/ Attack, Strength, Defense, Prayer, Runecrafting, Construction, Agility, Herblore,
                Thieving, Crafting, Fletching, Slayer, Hunter, Mining, Smithing, Cooking, Fishing, Firemaking,
                Woodcutting, Farming, Sailing, Health
            };
        }

        /// <summary>
        /// Returns the first skill, in priority order, that handles the chosen verb and can be used on the target right
        /// now. A null verb never matches, so actions without one never start a skill.
        /// </summary>
        public SkillSO FindFirstApplicableSkill(InteractionVerbSO verb, IInteractable target, Player player)
        {
            return Array.Find(AllSkills, (item) => item.Handles(verb) && item.CanUse(target, player));
        }
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
        public static void RegisterConverters()
        {
            ConverterGroup group = new("Skills Total Level Converter");

            group.AddConverter((ref SkillsSO skillsSO) =>
            {
                int totalLevel = 0;
                PropertyInfo[] properties = skillsSO.GetType().GetProperties()
                    .Where(property => property.PropertyType == typeof(SkillSO)).ToArray();
                foreach (PropertyInfo field in properties)
                {
                    SkillSO skill = field.GetValue(skillsSO) as SkillSO;
                    if (skill != null)
                    {
                        totalLevel += skill.CurrentLevel;
                    }
                }

                return $"Total Level: {totalLevel:N0}";
            });

            ConverterGroups.RegisterConverterGroup(group);
        }
    }
}
