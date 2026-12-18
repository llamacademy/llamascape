using UnityEngine;

namespace LlamAcademy.LlamaScape.DamageSystem
{
    public static class DamageableUtils
    {
        public static bool IsDestroyed(IDamageable damageable)
        {
            return damageable == null || (damageable is MonoBehaviour behaviour && behaviour == null);
        }
    }
}
