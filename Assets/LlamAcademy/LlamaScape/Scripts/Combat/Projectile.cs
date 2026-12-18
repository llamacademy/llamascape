using System.Collections;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.Ticker;
using LlamAcademy.LlamaScape.Utils;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Combat
{
    public static class Projectile
    {
        /// <summary>
        /// Applies the damage when the projectile lands. Runs on <see cref="SOCoroutineHelper"/> so it outlives the attacker.
        /// </summary>
        public static void Fire(GameObject prefab, float moveSpeed, Vector3 spawnPosition, IDamageable target,
            IAttacker attacker, int damage, bool applyHeightOffset = true)
        {
            SOCoroutineHelper.Instance.StartCoroutine(DoFire(prefab, moveSpeed, spawnPosition, target, attacker, damage, applyHeightOffset? Vector3.up : Vector3.zero));
        }

        private static IEnumerator DoFire(GameObject prefab, float moveSpeed, Vector3 spawnPosition, IDamageable target,
            IAttacker attacker, int damage, Vector3 targetOffset)
        {
            int approximateTileDistance = Mathf.FloorToInt(Vector3.Distance(spawnPosition, target.Transform.position));
            GameObject projectile = Object.Instantiate(
                prefab,
                spawnPosition,
                Quaternion.LookRotation((target.Transform.position - spawnPosition).normalized)
            );
            if (projectile.TryGetComponent(out MeshRenderer renderer))
            {
                renderer.enabled = true;
            }

            float time = 0;
            while (time < 1 && !DamageableUtils.IsDestroyed(target))
            {
                projectile.transform.position = Vector3.Slerp(spawnPosition, target.Transform.position + targetOffset, time);
                projectile.transform.forward = (target.Transform.position - spawnPosition).normalized;
                yield return null;
                time += Time.deltaTime * (moveSpeed / approximateTileDistance) / GlobalGameTicker.TICK_RATE;
            }

            if (DamageableUtils.IsDestroyed(target))
            {
                Object.Destroy(projectile);
                yield break;
            }

            projectile.transform.position = target.Transform.position + targetOffset;
            GlobalGameTicker.Instance.RegisterSingleTickAction(() =>
            {
                if (!DamageableUtils.IsDestroyed(target))
                {
                    target.TakeDamage(damage, attacker);
                }
            });
            yield return null;
            Object.Destroy(projectile);
        }
    }
}
