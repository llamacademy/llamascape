using UnityEngine;

namespace LlamAcademy.LlamaScape.Items
{
    public interface IEquippable
    {
        public GameObject EquippedPrefab { get; }
        public CombatStatBonuses StatBonuses { get; }
    }
}
