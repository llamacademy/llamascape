using System.Collections;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public class RuntimeUI : MonoBehaviour
    {
        [SerializeField] private ButtonIconMap[] ButtonIconMaps = new[]
        {
            new ButtonIconMap("account", null),
            new ButtonIconMap("attack-style", null),
            new ButtonIconMap("emotes", null),
            new ButtonIconMap("friends", null),
            new ButtonIconMap("grouping", null),
            new ButtonIconMap("inventory", null),
            new ButtonIconMap("music", null),
            new ButtonIconMap("prayers", null),
            new ButtonIconMap("quests", null),
            new ButtonIconMap("settings", null),
            new ButtonIconMap("spellbook", null),
            new ButtonIconMap("stats", null),
            new ButtonIconMap("worn-equipment", null)
        };

        private Dictionary<string, VisualElement> PanelNameMapping;
        private Dictionary<string, Button> ButtonNameMapping;
        private PanelRenderer PanelRenderer;

        private VisualElement Root;
        private VisualElement PanelContainer;
        private VisualElement ClickContextMenu;
        private VisualElement ClickIndicator;
        private Coroutine ClickIndicatorFadingCoroutine;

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
            Bus<PlayerClickEvent>.OnEvent += HandlePlayerClick;
        }

        private void OnDisable()
        {
            Bus<PlayerClickEvent>.OnEvent -= HandlePlayerClick;
            PanelRenderer.UnregisterUIReloadCallback(HandleUIReload);
        }

        private void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int _)
        {
            Root = rootElement;
            ClickIndicator = rootElement.Q("click-indicator");
            PanelContainer = rootElement.Q("panel-display");

            PanelNameMapping = new();
            ButtonNameMapping = new();
            for (int i = 0; i < ButtonIconMaps.Length; i++)
            {
                string panelName = $"{ButtonIconMaps[i].Name}-panel";
                string buttonName = $"{ButtonIconMaps[i].Name}-button";
                VisualElement panel = rootElement.Q(panelName);
                PanelNameMapping.Add(panelName, panel);
                Button button = rootElement.Q(buttonName).Q<Button>();
                ButtonNameMapping.Add(buttonName, button);
                VisualElement icon = button.Q("icon");
                icon.style.backgroundImage = new StyleBackground(ButtonIconMaps[i].Icon);

                button.RegisterCallback<ClickEvent>(evt =>
                {
                    evt.StopPropagation();
                    foreach (VisualElement element in PanelContainer.Children())
                    {
                        if (element != panel && !element.ClassListContains("hidden"))
                        {
                            element.AddToClassList("hidden");
                            element.pickingMode = PickingMode.Ignore;
                        }
                    }

                    panel.ToggleInClassList("hidden");
                    panel.pickingMode = panel.ClassListContains("hidden") ? PickingMode.Ignore : PickingMode.Position;
                    button.ToggleInClassList("active");
                    if (PanelContainer.ClassListContains("hidden") && !panel.ClassListContains("hidden"))
                    {
                        PanelContainer.RemoveFromClassList("hidden");
                        PanelContainer.pickingMode = PickingMode.Position;
                    }
                    else if (!PanelContainer.ClassListContains("hidden") && panel.ClassListContains("hidden"))
                    {
                        PanelContainer.AddToClassList("hidden");
                        PanelContainer.pickingMode = PickingMode.Ignore;
                    }
                });
            }
        }

        private void HandlePlayerClick(PlayerClickEvent evt)
        {
            if (evt.MouseButton != MouseButton.LeftMouse || evt.HitObjects == null)
            {
                return;
            }

            ClickIndicator.style.translate =
                RuntimePanelUtils.ScreenToPanel(Root.panel, new Vector2(
                    evt.ScreenPosition.x,
                    Screen.height - evt.ScreenPosition.y
                )) - new Vector2(ClickIndicator.resolvedStyle.width / 2f, ClickIndicator.resolvedStyle.height / 2f);
            if (ClickIndicatorFadingCoroutine != null)
            {
                StopCoroutine(ClickIndicatorFadingCoroutine);
            }

            ClickIndicatorFadingCoroutine = StartCoroutine(FadeOut(ClickIndicator, 0.5f));
            if (evt.HitObjects == null || evt.HitObjects.Length == 0)
            {
                ClickIndicator.style.backgroundColor = new StyleColor(new Color(0.75f, 0.75f, 0, 0.75f));
            }
            else
            {
                ClickIndicator.style.backgroundColor = new StyleColor(new Color(0.75f, 0, 0, 0.75f));
            }
        }

        private IEnumerator FadeOut(VisualElement element, float fadeTime)
        {
            float time = 0;
            float speed = 1 / fadeTime;
            while (time < 1)
            {
                time += Time.deltaTime * speed;
                element.style.opacity = Mathf.Lerp(1, 0, time);
                yield return null;
            }

            element.style.opacity = 0;
        }

        [System.Serializable]
        public class ButtonIconMap
        {
            public string Name;
            public Sprite Icon;

            public ButtonIconMap()
            {
            }

            public ButtonIconMap(string name, Sprite icon)
            {
                Name = name;
                Icon = icon;
            }
        }
    }
}
