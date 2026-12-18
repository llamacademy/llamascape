using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class ContextMenuLineItem : VisualElement 
    {
        public ContextMenuLineItem()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.ContextMenuLineItem.Load();
            template?.CloneTree(this);
        }
    }
}