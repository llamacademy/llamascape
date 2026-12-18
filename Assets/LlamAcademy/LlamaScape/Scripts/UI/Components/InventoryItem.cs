using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Events;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class InventoryItem : VisualElement
    {
        public VisualElement BackgroundImage { get; }
        private Label CountLabel;
        
        public InventoryItem()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.InventoryItem.Load();
            template?.CloneTree(this);

            BackgroundImage = this.Q("background-image");
            CountLabel = this.Q<Label>();
            BackgroundImage.RegisterCallback<ClickEvent>(HandleItemClick);
        }

        public void Bind(object dataSource)
        {
            this.dataSource = dataSource;

            if (dataSource is ItemSO itemSO)
            {
                CountLabel.EnableInClassList("hidden", !itemSO.IsStackable);
            }
            else if (dataSource == null)
            {
                BackgroundImage.style.backgroundImage = new StyleBackground();
                CountLabel.AddToClassList("hidden");
            }
        }

        private void HandleItemClick(ClickEvent evt)
        {
            if (dataSource is ItemSO item)
            {
                if (item.TryGetDefaultContextAction(out ContextAction defaultAction))
                {
                    Bus<UICommandIssuedEvent>.Raise(new UICommandIssuedEvent(item, defaultAction));
                }

                using MouseLeaveEvent mouseLeaveEvent = MouseLeaveEvent.GetPooled();
                mouseLeaveEvent.target = this;
                SendEvent(mouseLeaveEvent);
            }
        }
    }
}