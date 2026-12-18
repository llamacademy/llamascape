using System.Collections.Generic;
using LlamAcademy.LlamaScape.Ticker;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Editor
{
    // [CustomEditor(typeof(GlobalGameTicker))]
    public class GlobalGameTickerEditor : UnityEditor.Editor
    {
        private List<ActionsDisplay> actionDisplayList = new();

        // todo: how to make it dynamically update? OnInspectorGUI and add/remove elements?
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement rootInspectorElement = new ();

            GlobalGameTicker ticker = serializedObject.targetObject as GlobalGameTicker;
            // Dictionary<int, Dictionary<ActionType, GameAction>> actions = ticker.Actions;

            List<ActionsDisplay> actionDisplayList = new();
            // foreach (KeyValuePair<int, Dictionary<ActionType, GameAction>> kvp in actions)
            // {
            //     foreach (KeyValuePair<ActionType, GameAction> keyValuePair in kvp.Value)
            //     {
            //         MethodInfo methodInfo = keyValuePair.Value.Action.GetMethodInfo();
            //         UnityEngine.Object instance = EditorUtility.InstanceIDToObject(kvp.Key);
            //         actionDisplayList.Add(new ActionsDisplay(kvp.Key, keyValuePair.Key, methodInfo.Name, instance.name));
            //     }
            // }

            PropertyField ticksPropertyField = new(serializedObject.FindProperty("Tick"));
            // ticksPropertyField.SetEnabled(false);

            ListView listView = new(actionDisplayList, -1, MakeActionsDisplayVisualElement, BindItem);

            rootInspectorElement.Add(ticksPropertyField);
            rootInspectorElement.Add(new Label("Current Actions"));
            rootInspectorElement.Add(listView);

            return rootInspectorElement;
        }

        private void BindItem (VisualElement element, int index)
        {
            ActionsDisplayVisualElement actionsDisplayVisualElement = element as ActionsDisplayVisualElement;

            ActionsDisplay displayData = actionDisplayList[index];
            Label titleLabel = actionsDisplayVisualElement.Q<Label>("title");
            titleLabel.text = $"{displayData.ObjectName} ({displayData.ObjectId})";
            Label actionTypeLabel = actionsDisplayVisualElement.Q<Label>("action-type");
            actionTypeLabel.text = displayData.ActionType.ToString();
            Label action = actionsDisplayVisualElement.Q<Label>("action");
            action.text = displayData.ActionName;
        }

        private VisualElement MakeActionsDisplayVisualElement() => new ActionsDisplayVisualElement();
    }
}
