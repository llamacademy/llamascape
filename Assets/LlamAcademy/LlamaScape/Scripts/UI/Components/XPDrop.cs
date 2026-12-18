using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class XPDrop : VisualElement
    {
        private VisualElement Icon;
        private Label Label;
        
        public XPDrop()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.XPDrop.Load();
            template?.CloneTree(this);

            Icon = this.Q("icon");
            Label = this.Q<Label>();
            schedule.Execute(AnimateUp).ExecuteLater(100);
            schedule.Execute(RemoveFromHierarchy).ExecuteLater(1200);
        }

        public void SetAmount(int amount)
        {
            Label.SetText(amount.ToString("N0"));
        }

        private void AnimateUp()
        {
            AddToClassList("move-up-animation");
        }
    }
}