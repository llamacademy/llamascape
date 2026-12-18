using System.Collections.Generic;
using System.Linq;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player;
using LlamAcademy.LlamaScape.UI.Components;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Panels
{
    public class InventoryPanelController : AbstractPanelController
    {
        [SerializeField] private PlayerInventorySO Inventory;
        private List<InventoryItem> InventoryItems;
        private VisualElement ContextMenu;
        private Label ContextMenuLabel;
        private bool IsContextMenuActive;

        protected override void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            base.HandleUIReload(panelRenderer, rootElement, version);
            ContextMenu = Root.Q("inventory-panel__context-menu");
            ContextMenuLabel = ContextMenu.Q<Label>();
            InventoryItems = Root.Query<InventoryItem>("item").ToList();

            Debug.Log(
                $"Found {InventoryItems.Count} item slots in the inventory... Finding background visual elements to set icon based on {(Inventory != null ? Inventory.name : "null")} in the Inventory");

            for (int i = 0; i < InventoryItems.Count; i++)
            {
                InventoryItem item = InventoryItems[i];
                item.name = $"{i}"; // name important for drag and drop
                item.Bind(Inventory.Items[i].Item);
                item.RegisterCallback<MouseEnterEvent>(HandleMouseIn);
                item.RegisterCallback<MouseLeaveEvent>(HandleMouseOut);
                item.RegisterCallback<MouseMoveEvent>(HandleMouseMove);
                item.RegisterCallback<MouseUpEvent>(HandleMouseUp);
                new InventoryDragAndDropManipulator(InventoryItems, Root, item, Inventory);
            }
        }

        private void HandleMouseMove(MouseMoveEvent evt)
        {
            if (IsContextMenuActive)
            {
                PositionMenu(evt.mousePosition);
            }
        }

        private void HandleMouseOut(MouseLeaveEvent evt)
        {
            IsContextMenuActive = false;
            ContextMenu.style.visibility = Visibility.Hidden;
            ContextMenuLabel.text = string.Empty;
        }

        private void HandleMouseUp(MouseUpEvent evt)
        {
            if (evt.button == 1)
            {
                using MouseLeaveEvent mouseLeaveEvent = MouseLeaveEvent.GetPooled();
                mouseLeaveEvent.target = evt.target;
                HandleMouseOut(mouseLeaveEvent);
            }
        }

        private void HandleMouseIn(MouseEnterEvent evt)
        {
            if (evt.target is VisualElement { dataSource: ItemSO item } && !ClickContextMenuController.IsContextMenuOpen)
            {
                if (item.TryGetDefaultContextAction(out ContextAction defaultAction))
                {
                    ContextMenuLabel.text = defaultAction.Text;
                    IsContextMenuActive = true;
                    PositionMenu(evt.mousePosition);
                    ContextMenu.style.visibility = Visibility.Visible;
                }
            }
        }

        private void PositionMenu(Vector2 mousePosition)
        {
            Vector2 anchor = UIElementUtils.GetAnchorPosition(mousePosition, ContextMenu, Root, clampToBounds: false);
            ContextMenu.style.left = anchor.x;
            ContextMenu.style.top = anchor.y - 25; // give a bit of space above the mouse
        }

        private void Start()
        {
            Inventory.OnInventorySlotChanged += HandleInventorySlotChanged;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Inventory.OnInventorySlotChanged -= HandleInventorySlotChanged;
        }

        private void HandleInventorySlotChanged(int itemIndex, ItemSO newItem)
        {
            InventoryItems[itemIndex].Bind(newItem);
        }
    }
}
