using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    /// <summary>
    /// Conceptually, a Unity Content Directory for UI assets.
    /// However because Content Directories require the assets to be shipped with the build, they don't work out of the box with web builds.
    /// This uses Resources for now to avoid this problem. 
    /// </summary>
    [CreateAssetMenu(fileName = "UIContentRootAsset", menuName = "Content/UI Content Root Asset")]
    public class UIContentRootAsset : ScriptableObject
    {
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> ContextMenuLineItem { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> CurrentSkillXP { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> HealthBar { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> Hitsplat { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> InventoryItem { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> PanelButton { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> SkillDisplay { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> StatOrb { get; private set; }
        [field: SerializeField] public DirectLoadable<VisualTreeAsset> XPDrop { get; private set; }

        private const string RESOURCE_PATH = "UIContentRootAsset";

        private static UIContentRootAsset RootAsset;

        /// <summary>
        /// Loads the root asset from Resources/UIContentRootAsset. This is ideally a drop
        /// </summary>
        public static UIContentRootAsset GetRootAsset()
        {
            if (RootAsset == null)
            {
                RootAsset = Resources.Load<UIContentRootAsset>(RESOURCE_PATH);
                if (RootAsset == null)
                {
                    Debug.LogError($"[UIContentRootAsset] No UIContentRootAsset found at Resources/{RESOURCE_PATH}.");
                }
            }

            return RootAsset;
        }
    }
}
