using LlamAcademy.LlamaScape.Player.Skills;
using LlamAcademy.LlamaScape.Items;

namespace LlamAcademy.LlamaScape.DamageSystem
{
    public interface IAttackableTarget : IInteractable, IDamageable
    {
        public EnemyCombatStatBonuses CombatBonuses { get; }
        public SkillsSO Skills { get; }
    }
}
