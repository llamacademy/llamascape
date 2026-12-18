using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.Player.Skills;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PathMover Movement;
        [SerializeField] private PlayerInteractionManager InputManager;

        private Animator Animator;
        private Dictionary<int, AnimatorControllerParameterType> ParameterTypes;
        private ISkillAction ActiveAction;
        private int ActiveParameterHash;
        private static readonly int SPEED = Animator.StringToHash("Speed");
        private static readonly int DIE = Animator.StringToHash("Die");
        private static readonly int RESPAWN = Animator.StringToHash("Respawn");

        private void Awake()
        {
            Animator = GetComponent<Animator>();
            ParameterTypes = Animator.parameters.ToDictionary(parameter => parameter.nameHash, parameter => parameter.type);
        }

        private void OnEnable()
        {
            InputManager.OnActiveActionChanged += HandleActiveActionChanged;
            Movement.OnMove += HandleMoved;
            Movement.OnMovementCompleted += HandleMovementStopped;
            Bus<PlayerDeathEvent>.OnEvent += HandlePlayerDeath;
            Bus<PlayerRespawnEvent>.OnEvent += HandlePlayerRespawn;
        }

        private void OnDisable()
        {
            InputManager.OnActiveActionChanged -= HandleActiveActionChanged;
            Movement.OnMove -= HandleMoved;
            Movement.OnMovementCompleted -= HandleMovementStopped;
            Bus<PlayerDeathEvent>.OnEvent -= HandlePlayerDeath;
            Bus<PlayerRespawnEvent>.OnEvent -= HandlePlayerRespawn;
        }

        private void HandlePlayerDeath(PlayerDeathEvent evt)
        {
            if (ParameterTypes.ContainsKey(DIE))
            {
                Animator.SetTrigger(DIE);
            }
        }
        
        
        private void HandlePlayerRespawn(PlayerRespawnEvent evt)
        {
            if (ParameterTypes.ContainsKey(RESPAWN))
            {
                Animator.SetTrigger(RESPAWN);
            }
        }

        /// <summary>
        /// Stops the previous action's animation and listens for the new action's OnPerformed event. Only
        /// <see cref="ISkillAction.OnPerformed"/> is subscribed because every way an action ends funnels through
        /// <see cref="PlayerInteractionManager"/>, which raises this with null 🧠.
        /// </summary>
        private void HandleActiveActionChanged(ISkillAction action)
        {
            if (ActiveAction != null)
            {
                ActiveAction.OnPerformed -= HandlePerformed;
                StartCoroutine(StopAnimationNextFrame(ActiveParameterHash));
                ActiveAction = null;
            }

            if (action == null || !TryGetParameterHash(action, out int parameterHash)) return;

            ActiveAction = action;
            ActiveParameterHash = parameterHash;
            ActiveAction.OnPerformed += HandlePerformed;
        }

        /// <summary>
        /// The controller decides how an animation plays: a Bool parameter loops until the action ends, a Trigger plays once
        /// per action execution.
        /// </summary>
        private void HandlePerformed()
        {
            switch (ParameterTypes[ActiveParameterHash])
            {
                case AnimatorControllerParameterType.Bool:
                    Animator.SetBool(ActiveParameterHash, true);
                    break;
                case AnimatorControllerParameterType.Trigger:
                    Animator.SetTrigger(ActiveParameterHash);
                    break;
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
        /// Waits a frame to cancel an animation so it still plays. For example if the first chop on a tree
        /// depletes the tree, it should still play the animation. If we did it the same frame, no animation is played.
        /// </summary>
        private IEnumerator StopAnimationNextFrame(int parameterHash)
        {
            yield return null;
            StopAnimation(parameterHash);
        }

        /// <summary>
        /// Ends a loop or clears a trigger no transition consumed so it can't fire later as a "ghost animation".
        /// A clip that is already playing finishes through its exit-time transition.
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

        /// <summary>
        /// Sets <paramref name="parameterHash"/> from the Animator, returning if this was successful.
        /// </summary>
        private bool TryGetParameterHash(ISkillAction action, out int parameterHash)
        {
            parameterHash = 0;
            if (string.IsNullOrEmpty(action.AnimationParameter))
            {
                Debug.Log($"{action.GetType().Name} has no animation parameter and will not animate.", this);
                return false;
            }

            parameterHash = Animator.StringToHash(action.AnimationParameter);
            if (!ParameterTypes.ContainsKey(parameterHash))
            {
                Debug.LogWarning($"{action.GetType().Name} animation parameter \"{action.AnimationParameter}\" is not a parameter on the Animator Controller.", this);
                return false;
            }

            return true;
        }
    }
}
