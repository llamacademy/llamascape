using LlamAcademy.LlamaScape.Player;
using LlamAcademy.LlamaScape.UI.Events;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class StatOrb : VisualElement
    {
        private VisualElement Icon { get; }

        public StatOrb()
        {
            VisualTreeAsset asset = UIContentRootAsset.GetRootAsset()?.StatOrb.Load();
            asset?.CloneTree(this);

            if (asset != null)
            {
                VisualElement orb = this.Q("orb");
                orb.RegisterCallback<ClickEvent>(RaiseOrbClickEvent);

                Icon = this.Q("icon");
            }
        }

        public void Bind(AbstractOrbStatSO stat)
        {
            dataSource = stat;
            Icon.style.backgroundImage = new StyleBackground(stat.OrbSprite);
        }

        private void RaiseOrbClickEvent(ClickEvent _)
        {
            using OrbClickEvent evt = OrbClickEvent.GetPooled();
            evt.target = this;
            SendEvent(evt);
        }
    }
}