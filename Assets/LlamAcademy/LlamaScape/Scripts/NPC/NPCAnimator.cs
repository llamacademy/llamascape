using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LlamAcademy.LlamaScape.NPC
{
    [RequireComponent(typeof(Animator))]
    public class NPCAnimator : MonoBehaviour
    {
        [SerializeField] private PathMover Movement;
        [SerializeField] private AttackableNPC NPC;

        private Animator Animator;
        private Dictionary<int, AnimatorControllerParameterType> ParameterTypes;
        private RetaliationBehaviour Retaliation;
        private bool HasAttackParameter;
        private int AttackParameterHash;
        private static readonly int SPEED = Animator.StringToHash("Speed");
        private static readonly int DIE = Animator.StringToHash("Die");

        private void Awake()
        {
            Animator = GetComponent<Animator>();
            ParameterTypes = Animator.parameters.ToDictionary(parameter => parameter.nameHash, parameter => parameter.type);
            Retaliation = NPC.GetComponent<RetaliationBehaviour>();
            HasAttackParameter = TryGetAttackParameterHash(out AttackParameterHash);
        }

        private void OnEnable()
        {
            Movement.OnMove += HandleMoved;
            Movement.OnMovementCompleted += HandleMovementStopped;
            NPC.OnDeath += HandleDeath;

            if (Retaliation != null)
            {
                Retaliation.OnAttackPerformed += HandleAttackPerformed;
                Retaliation.OnRetaliationEnded += HandleRetaliationEnded;
            }
        }

        private void HandleDeath()
        {
            Animator.SetTrigger(DIE);
        }

        private void OnDisable()
        {
            Movement.OnMove -= HandleMoved;
            Movement.OnMovementCompleted -= HandleMovementStopped;
            NPC.OnDeath -= HandleDeath;

            if (Retaliation != null)
            {
                Retaliation.OnAttackPerformed -= HandleAttackPerformed;
                Retaliation.OnRetaliationEnded -= HandleRetaliationEnded;
            }
        }

        private void HandleMovementStopped()
        {
            Animator.SetFloat(SPEED, 0);
        }

        private void HandleMoved(int numberOfTiles)
        {
            Animator.SetFloat(SPEED, numberOfTiles);
        }

        /// <summary>
        /// Bool parameters loop until retaliation ends. Triggers play once per attack.
        /// </summary>
        private void HandleAttackPerformed()
        {
            if (!HasAttackParameter) return;

            switch (ParameterTypes[AttackParameterHash])
            {
                case AnimatorControllerParameterType.Bool:
                    Animator.SetBool(AttackParameterHash, true);
                    break;
                case AnimatorControllerParameterType.Trigger:
                    Animator.SetTrigger(AttackParameterHash);
                    break;
            }
        }

        private void HandleRetaliationEnded()
        {
            if (!HasAttackParameter) return;

            StartCoroutine(StopAnimationNextFrame(AttackParameterHash));
        }

        /// <summary>
        /// Waits a frame so the final attack still animates.
        /// </summary>
        private IEnumerator StopAnimationNextFrame(int parameterHash)
        {
            yield return null;
            StopAnimation(parameterHash);
        }

        /// <summary>
        /// Clears the parameter so it can't fire later as a "ghost animation".
        /// </summary>
        private void StopAnimation(int parameterHash)
        {
            switch (ParameterTypes[parameterHash])
            {
                case AnimatorControllerParameterType.Bool:
                    Animator.SetBool(parameterHash, false);
                    break;
                case AnimatorControllerParameterType.Trigger:
                    Animator.ResetTrigger(parameterHash);
                    break;
            }
        }

        private bool TryGetAttackParameterHash(out int parameterHash)
        {
            parameterHash = 0;
            if (NPC.Attack == null || string.IsNullOrEmpty(NPC.Attack.AttackAnimationParameter))
            {
                return false;
            }

            parameterHash = Animator.StringToHash(NPC.Attack.AttackAnimationParameter);
            if (!ParameterTypes.ContainsKey(parameterHash))
            {
                Debug.LogWarning($"{NPC.name} attack animation parameter \"{NPC.Attack.AttackAnimationParameter}\" is not a parameter on the Animator Controller.", this);
                return false;
            }

            return true;
        }
    }
}
