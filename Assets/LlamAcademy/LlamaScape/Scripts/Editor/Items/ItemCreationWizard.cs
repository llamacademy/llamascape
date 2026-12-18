using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Items.Editor
{
    public class ItemCreationWizard : EditorWindow
    {
        [SerializeField] private VisualTreeAsset VisualTreeAsset;
        private const string ITEM_ID_PATH = "Assets/LlamAcademy/LlamaScape/Scripts/Editor/Items/ItemIdHolder.asset";
        [MenuItem("Tools/Item Builder")]
        public static void ShowWindow()
        {
            ItemCreationWizard window = GetWindow<ItemCreationWizard>();
            window.titleContent = new GUIContent("Item Creation Wizard");

           SetupItemHolder();
        }

        private static void SetupItemHolder()
        {
            ItemIdHolder = AssetDatabase.LoadAssetAtPath<ItemIdHolderSO>(ITEM_ID_PATH);
            if (ItemIdHolder == null)
            {
                ItemIdHolder = CreateInstance<ItemIdHolderSO>();
                AssetDatabase.CreateAsset(ItemIdHolder, ITEM_ID_PATH);
            }
        }

        private Button CreateItemButton => rootVisualElement.Q<Button>("create-item");
        private ObjectField TemplateObject => rootVisualElement.Q<ObjectField>("template-field");
        private InspectorElement Inspector => rootVisualElement.Q<InspectorElement>("inspector");
        private TextField FolderNameTextField => rootVisualElement.Q<TextField>("folder-name");

        private static ItemIdHolderSO ItemIdHolder;
        private ItemSO CurrentItem;

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;

            VisualTreeAsset.CloneTree(root);

            SetupItemHolder();

            CurrentItem = CreateInstance<ItemSO>();
            CurrentItem.Id = ItemIdHolder.ItemId;

            Inspector.Bind(new SerializedObject(CurrentItem));
            CreateItemButton.RegisterCallback<ClickEvent>(CreateNewItem);
            TemplateObject.RegisterCallback<ChangeEvent<Object>>(HandleChangeTemplate);
        }

        private void HandleChangeTemplate(ChangeEvent<Object> evt)
        {
            CurrentItem = Instantiate(evt.newValue as ItemSO);
            CurrentItem.Id = ItemIdHolder.ItemId;
            Inspector.Bind(new SerializedObject(CurrentItem));
        }

        private void CreateNewItem(ClickEvent _)
        {
            if (CurrentItem == null)
            {
                Debug.LogError("CurrentItem SO is null! Cannot create!");
                return;
            }

            string folderName = FolderNameTextField.value;
            string fullyQualifiedFolderName = $"Assets/LlamAcademy/LlamaScape/Items/{folderName.Trim()}";
            if (!string.Empty.Equals(folderName.Trim()) && !AssetDatabase.IsValidFolder(fullyQualifiedFolderName))
            {
                AssetDatabase.CreateFolder("Assets/LlamAcademy/LlamaScape/Items/", folderName);
            }

            if (!AssetDatabase.IsValidFolder($"{fullyQualifiedFolderName}/{CurrentItem.ItemType.name.Trim()}s"))
            {
                AssetDatabase.CreateFolder(fullyQualifiedFolderName, CurrentItem.ItemType.name.Trim() + "s");
            }
            fullyQualifiedFolderName += $"/{CurrentItem.ItemType.name.Trim()}s";

            if (!AssetDatabase.IsValidFolder($"{fullyQualifiedFolderName}/Wielded Variants"))
            {
                AssetDatabase.CreateFolder(fullyQualifiedFolderName, "Wielded Variants");
            }
            if (!AssetDatabase.IsValidFolder($"{fullyQualifiedFolderName}/Ground Variants"))
            {
                AssetDatabase.CreateFolder(fullyQualifiedFolderName, "Ground Variants");
            }

            AssetDatabase.CreateAsset(CurrentItem, $"{fullyQualifiedFolderName}/{CurrentItem.Name.Trim()}.asset");
            AssetDatabase.SaveAssets();

            CurrentItem = CreateInstance<ItemSO>();
            ItemIdHolder.ItemId++;
            CurrentItem.Id = ItemIdHolder.ItemId;
            Inspector.Bind(new SerializedObject(CurrentItem));
            FolderNameTextField.value = string.Empty;
        }
    }
}
