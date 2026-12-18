using System.Collections.Generic;
using System.Linq;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player;
using LlamAcademy.LlamaScape.UI.Components;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    public class InventoryDragAndDropManipulator : PointerManipulator
    {
        private Vector2 TargetStartPosition { get; set; }
        private Vector3 PointerStartPosition { get; set; }
        private bool Enabled { get; set; }
        private VisualElement Root { get; }
        private VisualElement VirtualElement;
        private PlayerInventorySO Inventory;
        private List<InventoryItem> AllSlots;
        private long MinHoldDuration = 300; // in ms
        private bool IsMouseDown;

        public InventoryDragAndDropManipulator(List<InventoryItem> allSlots, VisualElement root, InventoryItem target, PlayerInventorySO inventory)
        {
            this.target = target;
            Root = root;
            AllSlots = allSlots;
            Inventory = inventory;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(PointerDownHandler);
            target.RegisterCallback<PointerMoveEvent>(PointerMoveHandler);
            target.RegisterCallback<PointerUpEvent>(PointerUpHandler);
            target.RegisterCallback<PointerCaptureOutEvent>(PointerCaptureOutHandler);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(PointerDownHandler);
            target.UnregisterCallback<PointerMoveEvent>(PointerMoveHandler);
            target.UnregisterCallback<PointerUpEvent>(PointerUpHandler);
            target.UnregisterCallback<PointerCaptureOutEvent>(PointerCaptureOutHandler);
        }

        // This method stores the starting position of target and the pointer,
        // makes target capture the pointer, and denotes that a drag is now in progress.
        private void PointerDownHandler(PointerDownEvent evt)
        {
            if (evt.button != 0) return;

            TargetStartPosition = new Vector2(
                target.worldBound.xMin - Root.worldBound.xMin,
                target.worldBound.yMin - Root.worldBound.yMin
            );
            PointerStartPosition = evt.position;

            IsMouseDown = true;

            Root.schedule.Execute(() =>
            {
                if (IsMouseDown)
                {
                    target.CapturePointer(evt.pointerId);
                    InventoryItem item = target as InventoryItem;
                    VirtualElement = new();
                    VirtualElement.AddToClassList("virtual-item");
                    VirtualElement.style.backgroundImage = item.BackgroundImage.resolvedStyle.backgroundImage;
                    Root.Add(VirtualElement);
                    VirtualElement.style.translate = new Vector2(
                        TargetStartPosition.x,
                        TargetStartPosition.y
                    );
                    Enabled = true;
                }
            }).StartingIn(MinHoldDuration);
        }

        // This method checks whether a drag is in progress and whether target has captured the pointer.
        // If both are true, calculates a new position for target within the bounds of the window.
        private void PointerMoveHandler(PointerMoveEvent evt)
        {
            if (Enabled && target.HasPointerCapture(evt.pointerId))
            {
                Vector3 pointerDelta = evt.position - PointerStartPosition;

                VirtualElement.style.translate = new Vector2(
                    Mathf.Clamp(TargetStartPosition.x + pointerDelta.x, 0, target.panel.visualTree.worldBound.width),
                    Mathf.Clamp(TargetStartPosition.y + pointerDelta.y, 0, target.panel.visualTree.worldBound.height));
            }
        }

        // This method checks whether a drag is in progress and whether target has captured the pointer.
        // If both are true, makes target release the pointer.
        private void PointerUpHandler(PointerUpEvent evt)
        {
            IsMouseDown = false;
            if (Enabled && target.HasPointerCapture(evt.pointerId))
            {
                target.ReleasePointer(evt.pointerId);
            }
        }

        // This method checks whether a drag is in progress. If true, queries the root
        // of the visual tree to find all slots, decides which slot is the closest one
        // that overlaps target, and sets the position of target so that it rests on top
        // of that slot. Sets the position of target back to its original position
        // if there is no overlapping slot.
        private void PointerCaptureOutHandler(PointerCaptureOutEvent evt)
        {
            if (Enabled)
            {
                List<InventoryItem> overlappingSlots = AllSlots.FindAll(OverlapsTarget);
                VisualElement closestOverlappingSlot = FindClosestSlot(overlappingSlots);
                VisualElement boundSlot = closestOverlappingSlot;

                Root.Remove(VirtualElement);
                ItemSO targetItem = target.dataSource as ItemSO;
                int targetItemIndex = int.Parse(target.name);
                int newItemIndex = int.Parse(boundSlot.name);

                // remove item from previous slot
                Inventory.Remove(targetItemIndex);

                if (boundSlot.dataSource is ItemSO newSlotItem)
                {
                    // remove item from new target
                    Inventory.Remove(newItemIndex);
                    // force insert the item in the new inventory index into the original target item's index (swap)
                    Inventory.InsertItemAtIndex(targetItemIndex, newSlotItem);
                }

                // force insert the original target into the dropped location
                Inventory.InsertItemAtIndex(newItemIndex, targetItem);

                Enabled = false;
            }
        }

        private bool OverlapsTarget(VisualElement slot)
        {
            return VirtualElement.worldBound.Overlaps(slot.worldBound);
        }

        private VisualElement FindClosestSlot(List<InventoryItem> slots)
        {
            List<InventoryItem> slotsList = slots.ToList();
            float bestDistanceSq = float.MaxValue;
            VisualElement closest = null;
            foreach (InventoryItem slot in slotsList)
            {
                Vector3 displacement = RootSpaceOfSlot(slot) - VirtualElement.resolvedStyle.translate;
                float distanceSq = displacement.sqrMagnitude;
                if (distanceSq < bestDistanceSq)
                {
                    bestDistanceSq = distanceSq;
                    closest = slot;
                }
            }

            return closest;
        }

        private Vector3 RootSpaceOfSlot(VisualElement slot)
        {
            Vector2 slotWorldSpace = slot.parent.LocalToWorld(slot.layout.position);
            return Root.WorldToLocal(slotWorldSpace);
        }
    }
}
