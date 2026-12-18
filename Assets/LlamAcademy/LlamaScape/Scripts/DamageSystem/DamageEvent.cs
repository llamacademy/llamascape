using LlamAcademy.LlamaScape.EventBus;

namespace LlamAcademy.LlamaScape.DamageSystem
{
    public readonly struct DamageEvent : IEvent
    {
        public IDamageable Damageable { get; }
        public int Damage { get; }

        public DamageEvent(IDamageable damageable, int damage)
        {
            Damageable = damageable;
            Damage = damage;
        }
    }
}
