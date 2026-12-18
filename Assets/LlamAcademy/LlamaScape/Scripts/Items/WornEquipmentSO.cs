using System;
using System.Collections.Generic;
using System.Linq;
using LlamAcademy.LlamaScape.Combat;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Items
{
    [CreateAssetMenu(fileName = "Worn Equipment", menuName = "Player/Worn Equipment")]
    public class WornEquipmentSO : ScriptableObject, IItemCollection
    {
        [SerializeField] private WornEquipmentSlot[] EquipmentSlots;

        private Dictionary<EquipmentSlot, WornEquipmentSlot> EquipmentSlotDictionary = new();

        private const int DEFAULT_ATTACK_SPEED = 4;
        private const string DEFAULT_ATTACK_ANIMATION = "Punch";

        /// <summary>
        /// Equipment change event.
        /// ItemSO 1 is the previous item in the slot (null if nothing was there).
        /// ItemSO 2 is the **new** item in the slot.
        /// </summary>
        public Action<EquipmentSlot, ItemSO, ItemSO> OnEquipmentChange;

        public bool HasRequiredItems(ItemTypeSO[] itemTypes)
        {
            return itemTypes.All(itemTypeSO => EquipmentSlots.Any(slot => slot.Item != null && slot.Item.ItemType == itemTypeSO));
        }

        public ItemSO GetItemOfType(ItemTypeSO itemTypeSO)
        {
            WornEquipmentSlot slot = EquipmentSlots.FirstOrDefault(item => item.Item != null && item.Item.ItemType == itemTypeSO);
            if (slot != null)
            {
                return slot.Item;
            }

            return null;
        }

        public ItemSO GetItemInSlot(EquipmentSlot slot)
        {
            if (EquipmentSlotDictionary.TryGetValue(slot, out WornEquipmentSlot wornEquipment))
            {
                return wornEquipment.Item;
            }

            return null;
        }

        public void EquipItem(ItemSO item)
        {
            ItemSO previousItem = GetItemInSlot(item.EquipSlot);

            EquipmentSlotDictionary[item.EquipSlot].Item = item;
            OnEquipmentChange?.Invoke(item.EquipSlot, previousItem, item);
        }

        public void UnequipItem(ItemSO item)
        {
            if (EquipmentSlotDictionary.TryGetValue(item.EquipSlot, out WornEquipmentSlot wornEquipmentSlot))
            {
                ItemSO itemInSlot = wornEquipmentSlot.Item;
                if (itemInSlot != item)
                {
                    Debug.LogError($"Attempted to unequip item ({item.Name} from slot {item.EquipSlot}, but {itemInSlot.Name} is equipped there! Not unequipping!");
                    return;
                }

                OnEquipmentChange?.Invoke(item.EquipSlot, item, null);
                EquipmentSlotDictionary[itemInSlot.EquipSlot].Item = null;
            }
            else
            {
                Debug.LogError($"Attempted to unequip item ({item.Name} from slot {item.EquipSlot}, but there was nothing equipped there!");
            }
        }

        public ItemSO UnequipItemInSlot(EquipmentSlot slot)
        {
            if (EquipmentSlotDictionary.TryGetValue(slot, out WornEquipmentSlot wornEquipmentSlot))
            {
                ItemSO oldItem = wornEquipmentSlot.Item;
                wornEquipmentSlot.Item = null;
                OnEquipmentChange?.Invoke(slot, oldItem, null);
                return oldItem;
            }

            return null;
        }

        public MeleeAttackType GetMeleeAttackType()
        {
            if (EquipmentSlotDictionary.TryGetValue(EquipmentSlot.Weapon, out WornEquipmentSlot wornEquipmentSlot) && wornEquipmentSlot.Item != null)
            {
                // TODO: items with attack styles.
                return MeleeAttackType.Slash;
            }

            return MeleeAttackType.Crush;
        }

        public RangedAttackType GetRangedAttackType()
        {
            if (EquipmentSlotDictionary.TryGetValue(EquipmentSlot.Weapon, out WornEquipmentSlot wornEquipmentSlot) && wornEquipmentSlot.Item is WeaponSO weapon)
            {
                return weapon.RangedAttackType;
            }

            return RangedAttackType.None;
        }

        public int GetAttackSpeed()
        {
            if (EquipmentSlotDictionary.TryGetValue(EquipmentSlot.Weapon, out WornEquipmentSlot wornEquipmentSlot) && wornEquipmentSlot.Item is WeaponSO weapon)
            {
                return weapon.AttackSpeed;
            }

            return DEFAULT_ATTACK_SPEED;
        }

        public string GetAttackAnimationParameter()
        {
            if (EquipmentSlotDictionary.TryGetValue(EquipmentSlot.Weapon, out WornEquipmentSlot wornEquipmentSlot) && wornEquipmentSlot.Item is WeaponSO weapon)
            {
                return weapon.AttackAnimationParameter;
            }

            return DEFAULT_ATTACK_ANIMATION;
        }

        public int GetStrengthBonus()
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item != null && item.Item is IEquippable equippable) ? equippable.StatBonuses.MeleeStrength : 0);
        }

        public int GetAttackBonus(MeleeAttackType attackType)
        {
            return EquipmentSlotDictionary.Values.Sum(item =>
            {
                if (item.Item == null || item.Item is not IEquippable equippable) return 0;

                switch(attackType)
                {
                    case MeleeAttackType.Stab:
                        return equippable.StatBonuses.StabAttack;
                    case MeleeAttackType.Slash:
                        return equippable.StatBonuses.SlashAttack;
                    case MeleeAttackType.Crush:
                        return equippable.StatBonuses.CrushAttack;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(attackType), attackType, null);
                }
            });
        }
        public int GetAttackBonus(RangedAttackType attackType)
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item == null || item.Item is not IEquippable equippable) ? 0 : equippable.StatBonuses.RangedAttack);
        }

        public int GetRangedStrengthBonus()
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item == null || item.Item is not IEquippable equippable) ? 0 : equippable.StatBonuses.RangedStrength);
        }

        public float GetMagicStrengthBonus()
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item == null || item.Item is not IEquippable equippable) ? 0 : equippable.StatBonuses.MagicStrength);
        }

        public int GetMagicAttackBonus()
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item == null || item.Item is not IEquippable equippable) ? 0 : equippable.StatBonuses.MagicAttack);
        }

        public int GetDefenseBonus(MeleeAttackType attackType)
        {
            return EquipmentSlotDictionary.Values.Sum(item =>
            {
                if (item.Item == null || item.Item is not IEquippable equippable) return 0;

                switch (attackType)
                {
                    case MeleeAttackType.Stab:
                        return equippable.StatBonuses.StabDefense;
                    case MeleeAttackType.Slash:
                        return equippable.StatBonuses.SlashDefense;
                    case MeleeAttackType.Crush:
                        return equippable.StatBonuses.CrushDefense;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(attackType), attackType, null);
                }
            });
        }

        public int GetRangedDefenseBonus()
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item == null || item.Item is not IEquippable equippable) ? 0 : equippable.StatBonuses.RangedDefense);
        }

        public int GetMagicDefenseBonus()
        {
            return EquipmentSlotDictionary.Values.Sum(item => (item.Item == null || item.Item is not IEquippable equippable) ? 0 : equippable.StatBonuses.MagicDefense);
        }

        private void OnEnable()
        {
            foreach (WornEquipmentSlot equipmentSlot in EquipmentSlots)
            {
                if (!EquipmentSlotDictionary.TryAdd(equipmentSlot.Slot, equipmentSlot))
                {
                    Debug.LogError($"Duplicate entries for {equipmentSlot.Slot} found in Worn Equipment! Double check the EquipmentSlots do not contain duplicate 'Slot' values.");
                }
            }
        }

        private void OnDisable()
        {
            // TODO: write to disk? load from disk on enable?
        }
    }
}
