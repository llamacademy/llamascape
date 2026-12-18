using System;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player;
using LlamAcademy.LlamaScape.Player.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Panels
{
    public class WornEquipmentPanelController : AbstractPanelController
    {
        [SerializeField] private WornEquipmentSO WornEquipment;
        [SerializeField] private PlayerInventorySO PlayerInventory;
        [SerializeField] private WornEquipmentDefaultSlotMapping[] DefaultSlotMapping = {
            new (EquipmentSlot.Helmet),
            new (EquipmentSlot.Cape),
            new (EquipmentSlot.Amulet),
            new (EquipmentSlot.Ammo),
            new (EquipmentSlot.Weapon),
            new (EquipmentSlot.Chest),
            new (EquipmentSlot.Shield),
            new (EquipmentSlot.Legs),
            new (EquipmentSlot.Hands),
            new (EquipmentSlot.Feet),
            new (EquipmentSlot.Ring)
        };

        private Dictionary<EquipmentSlot, VisualElement> EquipmentSlotElements = new(11);

        private VisualElement ContextMenu;
        private Label ContextMenuLabel;
        private bool IsContextMenuActive;

        protected override void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            base.HandleUIReload(panelRenderer, rootElement, version);
            ContextMenu = Root.Q("worn-equipment-panel__context-menu");
            ContextMenuLabel = ContextMenu.Q<Label>();
            EquipmentSlotElements.Clear();
            
            foreach (WornEquipmentDefaultSlotMapping mapping in DefaultSlotMapping)
            {
                VisualElement element = Root.Q(mapping.Slot.ToString().ToLower());
                element.dataSource = WornEquipment.GetItemInSlot(mapping.Slot);
                element.RegisterCallback<ClickEvent>((_) => HandleSlotClick(mapping.Slot));
                element.RegisterCallback<MouseEnterEvent>(HandleMouseIn);
                element.RegisterCallback<MouseLeaveEvent>(HandleMouseOut);
                element.RegisterCallback<MouseMoveEvent>(HandleMouseMove);
                element.RegisterCallback<MouseUpEvent>(HandleMouseUp);
                EquipmentSlotElements.Add(mapping.Slot, element);

                ItemSO itemInSlot = WornEquipment.GetItemInSlot(mapping.Slot);
                if (itemInSlot != null)
                {
                    element.style.backgroundImage = new StyleBackground(itemInSlot.DisplaySprite);
                    element.RemoveFromClassList("empty");
                }
                else if (mapping.DefaultSprite != null)
                {
                    element.style.backgroundImage = new StyleBackground(mapping.DefaultSprite);
                }
            }
        }

        private void Start()
        {
            WornEquipment.OnEquipmentChange += HandleEquipmentChange;
        }

        private void HandleMouseUp(MouseUpEvent evt)
        {
            if (evt.button == 1)
            {
                HandleMouseOut(new MouseLeaveEvent());
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            WornEquipment.OnEquipmentChange -= HandleEquipmentChange;
        }

        private void HandleSlotClick(EquipmentSlot slot)
        {
            if (PlayerInventory.IsFull || WornEquipment.GetItemInSlot(slot) == null) return; // TODO: if stackable item is already in inventory, can still unequip.

            Bus<UnequipItemRequestEvent>.Raise(new UnequipItemRequestEvent(WornEquipment.GetItemInSlot(slot)));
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

        private void HandleMouseIn(MouseEnterEvent evt)
        {
            if (evt.target is VisualElement { dataSource: ItemSO item } && !ClickContextMenuController.IsContextMenuOpen)
            {
                if (item.TryGetDefaultWornContextAction(out ContextAction defaultAction))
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

        private void HandleEquipmentChange(EquipmentSlot slot, ItemSO previousItem, ItemSO newItem)
        {
            bool isCombineRequest = previousItem != null && newItem != null && previousItem.IsStackable && previousItem.Id == newItem.Id;
            if (isCombineRequest)
            {
                newItem.Combine(previousItem.Count);
            }

            if (EquipmentSlotElements.TryGetValue(slot, out VisualElement element))
            {
                element.dataSource = newItem;
                if (newItem == null)
                {
                    element.AddToClassList("empty");
                    WornEquipmentDefaultSlotMapping mapping = Array.Find(DefaultSlotMapping, wornSlotMapping => wornSlotMapping.Slot == slot);
                    element.style.backgroundImage = new StyleBackground(mapping.DefaultSprite);
                }
                else
                {
                    element.RemoveFromClassList("empty");
                    element.style.backgroundImage = new StyleBackground();
                }

                Label labelElement = element.Q<Label>();
                if (labelElement != null)
                {
                    if (newItem != null && newItem.IsStackable)
                    {
                        labelElement.RemoveFromClassList("hidden");
                    }
                    else
                    {
                        labelElement.AddToClassList("hidden");
                    }
                }
            }

            // add previously equipped item back to inventory
            if (!isCombineRequest && previousItem != null)
            {
                PlayerInventory.Pickup(previousItem);
            }
        }

        [Serializable]
        private struct WornEquipmentDefaultSlotMapping
        {
            public EquipmentSlot Slot;
            public Sprite DefaultSprite;

            public WornEquipmentDefaultSlotMapping(EquipmentSlot slot)
            {
                Slot = slot;
                DefaultSprite = null;
            }
        }
    }
}
