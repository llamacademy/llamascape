using LlamAcademy.LlamaScape.Combat;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Items
{
    public class WeaponSO : ItemSO, IEquippable
    {
        [field: SerializeField] public GameObject EquippedPrefab { get; private set; }
        [field: SerializeField] public CombatStatBonuses StatBonuses { get; private set; }
        [field: SerializeField] public int AttackSpeed { get; private set; }= 4;
        [field: SerializeField] public int AttackRange { get; private set; }= 1;
        [field: SerializeField] public string AttackAnimationParameter { get; private set; }
        [field: SerializeField] public GameObject RangedProjectile { get; private set; }
        [field: SerializeField] public int ProjectileMoveSpeed { get; private set; }
        [field: SerializeField] public RangedAttackType RangedAttackType { get; private set; }
    }
}
