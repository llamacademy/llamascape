using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    /// <summary>
    /// Shows the left-click action for whatever the mouse is over in the top left of the screen.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public class HoverActionLabelController : MonoBehaviour
    {
        private PanelRenderer PanelRenderer;
        private VisualElement HoverAction;
        private Label HoverActionLabel;

        private string HoverText;
        private bool IsContextMenuOpen;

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
            Bus<HoverTargetChangedEvent>.OnEvent += HandleHoverTargetChanged;
            Bus<ContextMenuToggledEvent>.OnEvent += HandleContextMenuToggled;
        }

        private void OnDisable()
        {
            Bus<HoverTargetChangedEvent>.OnEvent -= HandleHoverTargetChanged;
            Bus<ContextMenuToggledEvent>.OnEvent -= HandleContextMenuToggled;
            PanelRenderer.UnregisterUIReloadCallback(HandleUIReload);
        }

        private void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            HoverAction = rootElement.Q("hover-action");
            HoverActionLabel = HoverAction.Q<Label>();
            RefreshUI();
        }

        private void HandleHoverTargetChanged(HoverTargetChangedEvent evt)
        {
            HoverText = evt.IsOverWorld
                ? ContextMenuEntries.FormatHoverText(ContextMenuEntries.Build(evt.Interactables))
                : null;
            RefreshUI();
        }

        private void HandleContextMenuToggled(ContextMenuToggledEvent evt)
        {
            IsContextMenuOpen = evt.IsOpen;
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (HoverAction == null)
            {
                return;
            }

            bool isVisible = !IsContextMenuOpen && !string.IsNullOrEmpty(HoverText);
            HoverActionLabel.text = isVisible ? HoverText : string.Empty;
            HoverAction.EnableInClassList("hidden", !isVisible);
        }
    }
}
