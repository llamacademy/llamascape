using LlamAcademy.LlamaScape.Combat;
using UnityEngine;

namespace LlamAcademy.LlamaScape.NPC
{
    [CreateAssetMenu(fileName = "NPC Attack", menuName = "NPC/Attack")]
    public class NPCAttackSO : ScriptableObject
    {
        [field: SerializeField] public CombatStyle CombatStyle { get; private set; } = CombatStyle.Melee;
        [field: SerializeField] public MeleeAttackType MeleeAttackType { get; private set; } = MeleeAttackType.Crush;
        [field: SerializeField] public int AttackRange { get; private set; } = 1;
        [field: SerializeField] public int AttackSpeed { get; private set; } = 4;
        [field: SerializeField] public int MaxHit { get; private set; } = 1;
        [field: SerializeField] public string AttackAnimationParameter { get; private set; } = "Attack";
        [field: SerializeField] public GameObject Projectile { get; private set; }
        [field: SerializeField] public int ProjectileMoveSpeed { get; private set; } = 6;
    }
}
