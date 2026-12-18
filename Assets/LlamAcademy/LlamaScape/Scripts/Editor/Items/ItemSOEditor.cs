using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Items.Editor
{
    [CustomEditor(typeof(ItemSO))]
    public class ItemSOEditor : UnityEditor.Editor
    {
        [SerializeField] private VisualTreeAsset VisualTreeAsset;

        private const string ITEM_TYPE_PATH = "Assets/LlamAcademy/Items/Item Types/{0}";
        private Button NewItemTypeButton;
        private Button CreateNewItemTypeButton;
        private TextField NewItemTypeName;
        private Label ItemTypeErrorLabel;
        private VisualElement NewItemTypeContainer;
        private PropertyField IsStackableField;
        private PropertyField CountField;

        public override VisualElement CreateInspectorGUI()
        {
             VisualElement root = new VisualElement();

            VisualTreeAsset.CloneTree(root);

            NewItemTypeButton = root.Q<Button>("new-item-type");
            NewItemTypeButton.RegisterCallback<ClickEvent>(HandleClickNewItem);

            CreateNewItemTypeButton = root.Q<Button>("create-new-item-type");
            CreateNewItemTypeButton.RegisterCallback<ClickEvent>(HandleCreateNewItemType);

            NewItemTypeName = root.Q<TextField>("item-type-name");
            NewItemTypeName.RegisterCallback<ChangeEvent<string>>(HandleTextChange);

            ItemTypeErrorLabel = root.Q<Label>("item-type-error");
            NewItemTypeContainer = root.Q("new-item-type-container");

            IsStackableField = root.Q<PropertyField>("is-stackable");
            CountField = root.Q<PropertyField>("count");
            IsStackableField.RegisterValueChangeCallback(HandleIsStackableChange);
            SerializedProperty property = serializedObject.FindProperty(IsStackableField.bindingPath);
            CountField.SetEnabled(property.boolValue);
            if (!property.boolValue)
            {
                SerializedProperty countProperty = serializedObject.FindProperty(CountField.bindingPath);
                countProperty.intValue = 1;
                serializedObject.ApplyModifiedProperties();
            }

            return root;
        }

        private void HandleIsStackableChange(SerializedPropertyChangeEvent evt)
        {
            CountField.SetEnabled(evt.changedProperty.boolValue);
            if (!evt.changedProperty.boolValue)
            {
                SerializedProperty countProperty = serializedObject.FindProperty(CountField.bindingPath);
                countProperty.intValue = 1;
                serializedObject.ApplyModifiedProperties();
            }
        }

        private void HandleTextChange(ChangeEvent<string> evt)
        {
            CreateNewItemTypeButton.SetEnabled(evt.newValue.Length > 0);
            ItemTypeErrorLabel.AddToClassList("hidden");
            CreateNewItemTypeButton.SetEnabled(true);
        }

        private void HandleCreateNewItemType(ClickEvent evt)
        {
            string desiredNewItemType = string.Format(ITEM_TYPE_PATH, NewItemTypeName.value);
            if (AssetDatabase.AssetPathExists($"{desiredNewItemType}.asset"))
            {
                ItemTypeErrorLabel.text = "Item type already exists!";
                ItemTypeErrorLabel.RemoveFromClassList("hidden");
                CreateNewItemTypeButton.SetEnabled(false);
            }
            else
            {
                HandleHideNewItem(evt);
                ItemTypeErrorLabel.AddToClassList("hidden");
                ItemTypeSO newItemType = CreateInstance<ItemTypeSO>();
                AssetDatabase.CreateAsset(newItemType, $"{desiredNewItemType}.asset");
                AssetDatabase.SaveAssets();

                SerializedProperty property = serializedObject.FindProperty("<ItemType>k__BackingField");
                property.objectReferenceValue = newItemType;
                serializedObject.ApplyModifiedProperties();
            }
        }

        private void HandleClickNewItem(ClickEvent _)
        {
            NewItemTypeButton.text = "Hide";
            NewItemTypeButton.UnregisterCallback<ClickEvent>(HandleClickNewItem);
            NewItemTypeButton.RegisterCallback<ClickEvent>(HandleHideNewItem);

            NewItemTypeContainer.RemoveFromClassList("hidden");
        }

        private void HandleHideNewItem(ClickEvent _)
        {
            NewItemTypeButton.text = "New";
            NewItemTypeButton.RegisterCallback<ClickEvent>(HandleClickNewItem);
            NewItemTypeButton.UnregisterCallback<ClickEvent>(HandleHideNewItem);
            NewItemTypeContainer.AddToClassList("hidden");
        }
    }
}
