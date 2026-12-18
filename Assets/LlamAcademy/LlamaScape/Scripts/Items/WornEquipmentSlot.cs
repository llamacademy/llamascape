using UnityEngine;

namespace LlamAcademy.LlamaScape.Items
{
    [CreateAssetMenu(fileName = "Worn Equipment Slot", menuName = "Player/Worn Equipment Slot")]
    public class WornEquipmentSlot : ScriptableObject
    {
        [field: SerializeField] public EquipmentSlot Slot { get; private set; }
        [field: SerializeField] public ItemSO Item { get; set; }
    }
}
