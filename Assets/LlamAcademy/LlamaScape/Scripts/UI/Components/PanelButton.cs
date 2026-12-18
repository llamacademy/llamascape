using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class PanelButton : VisualElement
    {
        private Button Button;

        public PanelButton()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.PanelButton.Load();
            template?.CloneTree(this);

            Button = this.Q<Button>("panel-button");
        }
    }
}