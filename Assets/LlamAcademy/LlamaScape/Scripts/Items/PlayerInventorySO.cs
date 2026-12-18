using System;
using System.Linq;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Events;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    [CreateAssetMenu(fileName = "Inventory", menuName = "Player/Inventory")]
    public class PlayerInventorySO : ScriptableObject, IItemCollection
    {
        [field: SerializeField] public InventorySlot[] Items { get; private set; } = new InventorySlot[28];

        public bool IsFull => Items.All(item => item.Item != null);

        public event Action<int, ItemSO> OnInventorySlotChanged;

        private void OnEnable()
        {
            Bus<PickupItemEvent>.OnEvent += HandlePickupItem;
            for (int i = 0; i < Items.Length; i++)
            {
                Items[i] = new InventorySlot(i, null);
            }
        }

        private void Disable()
        {
            Bus<PickupItemEvent>.OnEvent -= HandlePickupItem;
            // todo: write to disk? load from disk on enable?
        }

        public void Pickup(ItemSO item)
        {
            HandlePickupItem(new PickupItemEvent(item));
        }

        private void HandlePickupItem(PickupItemEvent evt)
        {
            if (evt.Item.Count == 0)
            {
                Debug.Log($"Picked up {evt.Item.Name} with a count of 0! Ignoring this item.");
                return;
            }

            bool shouldInsertItemIntoFirstAvailableSlot = true;
            if (evt.Item.IsStackable)
            {
                int existingItemIndex = Array.FindIndex(Items, item => item.Item != null && item.Item.Id == evt.Item.Id);
                if (existingItemIndex != -1)
                {
                    shouldInsertItemIntoFirstAvailableSlot = false;
                    Items[existingItemIndex].Item.Combine(evt.Item.Count);
                }
            }

            if (shouldInsertItemIntoFirstAvailableSlot)
            {
                int firstAvailableIndex = Array.FindIndex(Items, item => item.Item == null);
                if (firstAvailableIndex != -1)
                {
                    Items[firstAvailableIndex].Item = evt.Item;
                    OnInventorySlotChanged?.Invoke(firstAvailableIndex, evt.Item);
                }
            }
        }

        public void Remove(int inventoryIndex)
        {
            if (Items[inventoryIndex] != null)
            {
                Items[inventoryIndex].Item = null;
                OnInventorySlotChanged?.Invoke(inventoryIndex, null);
            }
        }

        public void InsertItemAtIndex(int inventoryIndex, ItemSO item)
        {
            if (Items[inventoryIndex].Item != null)
            {
                Debug.LogWarning($"Inserting item at index {inventoryIndex} but there is already an item here. This may result in item loss!");
            }

            Items[inventoryIndex].Item = item;
            OnInventorySlotChanged?.Invoke(inventoryIndex, item);
        }

        public void Remove(ItemSO item)
        {
            int inventoryIndex = Array.FindIndex(Items, inventoryItem => inventoryItem.Item == item);
            if (inventoryIndex >= 0)
            {
                Items[inventoryIndex].Item = null;
                OnInventorySlotChanged?.Invoke(inventoryIndex, null);
            }
        }

        public bool HasRequiredItems(ItemTypeSO[] itemTypes)
        {
            return itemTypes.All(itemTypeSO => Items.Any(slot => slot.Item != null && slot.Item.ItemType == itemTypeSO));
        }

        public ItemSO GetItemOfType(ItemTypeSO itemType)
        {
            InventorySlot slot = Items.FirstOrDefault(item => item.Item != null && item.Item.ItemType == itemType);
            if (slot != null)
            {
                return slot.Item;
            }

            return null;
        }

        [Serializable]
        public class InventorySlot
        {
            [field: SerializeField] public int Index { get; private set; }
            [field: SerializeField] public ItemSO Item { get; set; }

            public InventorySlot(int index, ItemSO item)
            {
                Index = index;
                Item = item;
            }
        }
    }
}
