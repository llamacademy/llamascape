using UnityEngine;

namespace LlamAcademy.LlamaScape.Items
{
    [CreateAssetMenu(fileName = "Armor", menuName = "Items/Armor")]
    public class ArmorSO : ItemSO, IEquippable
    {
        [field: SerializeField] public GameObject EquippedPrefab { get; private set; }
        [field: SerializeField] public CombatStatBonuses StatBonuses { get; private set; }
        [field: SerializeField] public BodyPart CoveredBodyParts { get; private set; }
    }
}
