using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class Hitsplat : VisualElement
    {
        private Label Label;
        private VisualElement Background;
        
        public Hitsplat() 
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.Hitsplat.Load();
            template?.CloneTree(this);
            pickingMode = PickingMode.Ignore;
            style.width = 48;
            style.height = 48;

            Label = this.Q<Label>();
            Background = this.Q("background");
        }

        public void SetDamage(int damage)
        {
            if (damage == 0)
            {
                Background.AddToClassList("no-damage");
            }
            else
            {
                Background.AddToClassList("damage-taken");
            }

            Label.text = damage.ToString("N0");
        }
    }
}