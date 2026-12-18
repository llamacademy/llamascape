using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class HealthBar : VisualElement
    {
        private VisualElement Fill;

        public HealthBar()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.HealthBar.Load();
            template?.CloneTree(this);
            pickingMode = PickingMode.Ignore;
            style.width = 60;
            style.height = 10;

            Fill = this.Q("fill");
        }

        public void SetHealth(int current, int max)
        {
            float healthPercent = max <= 0 ? 0 : Mathf.Clamp01((float)current / max) * 100;
            Fill.style.width = Length.Percent(healthPercent);
        }
    }
}
