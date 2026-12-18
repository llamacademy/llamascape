using System;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.Items;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    public class PlayerWornEquipmentManager : MonoBehaviour
    {
        [SerializeField] private WornEquipmentSO WornEquipment;
        [SerializeField] private CharacterSkeleton Skeleton;

        [SerializeField] private WornEquipmentTransformMapping[] EquipmentTransformMappings =
        {
            new(EquipmentSlot.Helmet),
            new(EquipmentSlot.Cape),
            new(EquipmentSlot.Amulet),
            new(EquipmentSlot.Ammo),
            new(EquipmentSlot.Weapon),
            new(EquipmentSlot.Chest),
            new(EquipmentSlot.Shield),
            new(EquipmentSlot.Legs),
            new(EquipmentSlot.Hands),
            new(EquipmentSlot.Feet),
            new(EquipmentSlot.Ring)
        };

        [SerializeField] private BodyPartRendererMapping[] BodyPartRendererMappings =
        {
            new(BodyPart.Hair),
            new(BodyPart.Head),
            new(BodyPart.Face),
            new(BodyPart.Ears),
            new(BodyPart.Chest),
            new(BodyPart.Cleavage),
            new(BodyPart.Midriff),
            new(BodyPart.Pelvis),
            new(BodyPart.LeftUpperArm),
            new(BodyPart.RightUpperArm),
            new(BodyPart.LeftForearm),
            new(BodyPart.RightForearm),
            new(BodyPart.LeftHand),
            new(BodyPart.RightHand),
            new(BodyPart.LeftThigh),
            new(BodyPart.RightThigh),
            new(BodyPart.LeftShin),
            new(BodyPart.RightShin),
            new(BodyPart.LeftFoot),
            new(BodyPart.RightFoot)
        };

        private Dictionary<EquipmentSlot, GameObject> EquippedItemVisualizations = new();
        private Dictionary<EquipmentSlot, BodyPart> CoveredBodyPartsBySlot = new();

        private void Start()
        {
            foreach (WornEquipmentTransformMapping mapping in EquipmentTransformMappings)
            {
                EquippedItemVisualizations.Add(mapping.Slot, null);
                SpawnEquippedItem(WornEquipment.GetItemInSlot(mapping.Slot));
            }

            WornEquipment.OnEquipmentChange += HandleEquipmentChange;
        }

        private void OnDisable()
        {
            WornEquipment.OnEquipmentChange -= HandleEquipmentChange;
        }

        private void SpawnEquippedItem(ItemSO item)
        {
            if (item == null || item is not IEquippable equippable) return;

            if (EquippedItemVisualizations.TryGetValue(item.EquipSlot, out GameObject existingItem) && existingItem != null)
            {
                DespawnEquippedItem(item.EquipSlot);
            }

            WornEquipmentTransformMapping mapping = Array.Find(EquipmentTransformMappings, (equipmentMapping) => item.EquipSlot == equipmentMapping.Slot);

            if (mapping.SpawnParent == null)
            {
                Debug.LogError($"Missing transform mapping for slot {item.EquipSlot}! Unable to show items equipped in this slot!");
                return;
            }

            if (equippable.EquippedPrefab == null)
            {
                //Debug.LogError($"Item {item.Name} is equipped in slot {item.EquipSlot} but has no equipped prefab! Unable to show this item on the player!");
                return;
            }

            GameObject instance = Instantiate(equippable.EquippedPrefab, mapping.SpawnParent);
            instance.transform.localPosition = equippable.EquippedPrefab.transform.position;
            instance.transform.localRotation = equippable.EquippedPrefab.transform.rotation;

            if (instance.GetComponentInChildren<SkinnedMeshRenderer>() != null)
            {
                // only bind if the instance has a SMR. Weapons, for example, don't have this.
                Skeleton.Bind(instance);
            }

            EquippedItemVisualizations[mapping.Slot] = instance;

            if (item is ArmorSO armor)
            {
                CoveredBodyPartsBySlot[mapping.Slot] = armor.CoveredBodyParts;
                UpdateBodyPartVisibility();
            }
        }

        private void DespawnEquippedItem(EquipmentSlot slot)
        {
            if (EquippedItemVisualizations.TryGetValue(slot, out GameObject instance))
            {
                Destroy(instance);
            }

            if (CoveredBodyPartsBySlot.Remove(slot))
            {
                UpdateBodyPartVisibility();
            }
        }

        /// <summary>
        /// Hides every body part renderer covered by at least one equipped armor piece and shows the rest.
        /// A part stays hidden while any equipped armor still covers it, even if another piece covering it is removed.
        /// </summary>
        private void UpdateBodyPartVisibility()
        {
            BodyPart hiddenBodyParts = BodyPart.None;
            foreach (BodyPart coveredBodyParts in CoveredBodyPartsBySlot.Values)
            {
                hiddenBodyParts |= coveredBodyParts;
            }

            foreach (BodyPartRendererMapping mapping in BodyPartRendererMappings)
            {
                bool isHidden = (hiddenBodyParts & mapping.Part) != 0;
                foreach (Renderer bodyPartRenderer in mapping.Renderers)
                {
                    bodyPartRenderer.enabled = !isHidden;
                }
            }
        }

        private void HandleEquipmentChange(EquipmentSlot slot, ItemSO previousItem, ItemSO nextItem)
        {
            DespawnEquippedItem(slot);
            SpawnEquippedItem(nextItem);
        }

        [System.Serializable]
        private struct WornEquipmentTransformMapping
        {
            public EquipmentSlot Slot;
            public Transform SpawnParent;

            public WornEquipmentTransformMapping(EquipmentSlot slot)
            {
                Slot = slot;
                SpawnParent = null;
            }
        }

        [System.Serializable]
        private struct BodyPartRendererMapping
        {
            public BodyPart Part;
            public Renderer[] Renderers;

            public BodyPartRendererMapping(BodyPart part)
            {
                Part = part;
                Renderers = Array.Empty<Renderer>();
            }
        }
    }
}
