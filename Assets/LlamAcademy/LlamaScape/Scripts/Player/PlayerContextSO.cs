using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Skills;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    [CreateAssetMenu(fileName = "Player Context", menuName = "Player/Context")]
    public class PlayerContextSO : ScriptableObject
    {
        [field: SerializeField] public SkillsSO Skills { get; private set; }
        [field: SerializeField] public PlayerInventorySO Inventory { get; private set; }
        [field: SerializeField] public WornEquipmentSO WornEquipment { get; private set; }
        [field: SerializeField] public RunEnergySO RunEnergy { get; private set; }
        [field: SerializeField] public SpecialAttackEnergySO SpecialAttackEnergy { get; private set; }
        [field: SerializeField] public HitpointsSO Hitpoints { get; private set; }
    }
}