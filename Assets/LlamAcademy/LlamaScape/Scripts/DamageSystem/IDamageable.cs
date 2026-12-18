using System;
using UnityEngine;

namespace LlamAcademy.LlamaScape.DamageSystem
{
    public interface IDamageable
    {
        public Transform Transform { get; }
        public int CurrentHealth { get; }
        public int MaxHealth { get; }
        /// <summary>
        /// World position above this damageable where overhead UI, such as the health bar, is displayed.
        /// </summary>
        public Vector3 OverheadPosition { get; }
        /// <summary>
        /// Try to take the provided damage. Return the actual damage applied.
        /// </summary>
        /// <param name="damage"></param>
        /// <param name="attacker"></param>
        /// <returns></returns>
        public int TakeDamage(int damage, IAttacker attacker);

        /// <summary>
        /// First int is the damage, second is current hp
        /// </summary>
        public event Action<int, int> OnTakeDamage;
    }
}
