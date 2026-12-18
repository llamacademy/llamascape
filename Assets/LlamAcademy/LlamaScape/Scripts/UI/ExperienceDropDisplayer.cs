using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Skills.Events;
using LlamAcademy.LlamaScape.UI.Components;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public class ExperienceDropDisplayer : MonoBehaviour
    {
        [SerializeField] private long HideDelay = 10_000;
        private PanelRenderer PanelRenderer;

        private VisualElement Container;
        private CurrentSkillXP CurrentSkillXP;

        private void Awake()
        {
            PanelRenderer = GetComponent<PanelRenderer>();
        }

        private void OnEnable()
        {
            PanelRenderer.RegisterUIReloadCallback(HandleUIReload);
        }

        private void Start()
        {
            Bus<ExperienceGainedEvent>.OnEvent += HandleExperienceGained;
        }

        private void OnDisable()
        {
            Bus<ExperienceGainedEvent>.OnEvent -= HandleExperienceGained;
            PanelRenderer.UnregisterUIReloadCallback(HandleUIReload);
        }

        private void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int _)
        {
            Container = rootElement.Q("xp-drop-container");
            CurrentSkillXP = Container.Q<CurrentSkillXP>("current-skill-xp-template");
        }

        private void HandleExperienceGained(ExperienceGainedEvent evt)
        {
            Container.RemoveFromClassList("hidden");
            Container.AddToClassList("flex");
            CurrentSkillXP.Bind(evt.Skill);
            Container.schedule.Execute(HideXPContainer).ExecuteLater(HideDelay);
            ShowXPDrop(evt);
        }

        private void ShowXPDrop(ExperienceGainedEvent evt)
        {
            XPDrop xpDropContainer = new();
            Container.Add(xpDropContainer);
            xpDropContainer.SetAmount(evt.Amount);
            xpDropContainer.dataSource = evt.Skill;
            xpDropContainer.AddToClassList("xp-drop-container");
        }

        private void HideXPContainer()
        {
            Container.AddToClassList("hidden");
            Container.RemoveFromClassList("flex");
        }
    }
}
