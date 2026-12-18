using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Editor
{
    public class ActionsDisplayVisualElement : VisualElement
    {
        public ActionsDisplayVisualElement()
        {
            Label action = new();
            Label actionType = new();
            Label titleLabel = new();

            titleLabel.name = "title";
            action.name = "action";
            actionType.name = "action-type";

            style.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
            style.borderBottomColor = Color.ghostWhite;
            style.borderTopColor = Color.ghostWhite;
            style.borderLeftColor = Color.ghostWhite;
            style.borderRightColor = Color.ghostWhite;
            style.borderBottomLeftRadius = 8;
            style.borderBottomRightRadius = 8;
            style.borderTopLeftRadius = 8;
            style.borderTopRightRadius = 8;

            Add(titleLabel);
            VisualElement alignHorizontalContainer = new();
            alignHorizontalContainer.style.flexDirection = FlexDirection.Row;
            alignHorizontalContainer.Add(actionType);
            alignHorizontalContainer.Add(action);
            Add(alignHorizontalContainer);
        }
    }
}
