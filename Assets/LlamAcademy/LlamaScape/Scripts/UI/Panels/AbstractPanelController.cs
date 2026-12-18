using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Panels
{
    [RequireComponent(typeof(PanelRenderer))]
    public abstract class AbstractPanelController : MonoBehaviour
    {
        [SerializeField] protected string RootElementName;
        protected PanelRenderer PanelRenderer;
        protected VisualElement Root;

        protected virtual void Awake()
        {
            PanelRenderer = GetComponent<PanelRenderer>();
        }

        protected virtual void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            Root = rootElement.Q(RootElementName);
        }

        protected void OnEnable()
        {
            PanelRenderer.RegisterUIReloadCallback(HandleUIReload);
        }

        protected virtual void OnDisable()
        {
            PanelRenderer.UnregisterUIReloadCallback(HandleUIReload);
        }
    }
}
