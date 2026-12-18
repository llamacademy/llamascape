using LlamAcademy.LlamaScape.Player;
using LlamAcademy.LlamaScape.Player.Skills;
using UnityEditor;
using UnityEngine;
using Unity.Mathematics;

namespace LlamAcademy.LlamaScape.Editor.Player.Skills
{
    [InitializeOnLoad]
    [CustomEditor(typeof(Ranged))]
    public class RangedEditor : UnityEditor.Editor
    {
        static RangedEditor()
        {
            // Register a global hook to draw in the Scene View regardless of selection
            SceneView.duringSceneGui += OnSceneGUIInternal;
        }

        private static void OnSceneGUIInternal(SceneView sceneView)
        {
            if (!Application.isPlaying) return;

            if (Selection.activeObject is Ranged ranged && TryGetActiveAction(ranged, out RangedCombatAction action))
            {
                DrawLoS(action);
            }
        }

        /// <summary>
        /// Finds the player's in-progress action for <paramref name="ranged"/>.
        /// Because the Ranged SkillSO doesn't have the runtime info, we need to find the active action from the PlayerInteractionManager 
        /// </summary>
        private static bool TryGetActiveAction(Ranged ranged, out RangedCombatAction action)
        {
            PlayerInteractionManager manager = FindAnyObjectByType<PlayerInteractionManager>();
            action = manager != null ? manager.ActiveAction as RangedCombatAction : null;
            return action != null && action.Skill == ranged;
        }

        private static void DrawLoS(RangedCombatAction action)
        {
            IInteractable targetInteractable = action.Target;
            PathMover movement = action.Player.Movement;

            if (targetInteractable == null || movement == null) return;

            int2 startTile = movement.CurrentTile;
            int2 endTile = movement.ConvertWorldPositionToGridPosition(targetInteractable.WorldPosition);

            // Handle target being a PathMover (like an NPC)
            if (targetInteractable is MonoBehaviour mono && mono.TryGetComponent(out PathMover targetMover))
            {
                endTile = targetMover.CurrentTile;
            }

            bool hasLoS = movement.HasLineOfSightTo(endTile, out int distance);

            Vector3 startPos = movement.ConvertGridPositionToWorldPosition(startTile);
            Vector3 endPos = movement.ConvertGridPositionToWorldPosition(endTile);

            Handles.color = hasLoS ? Color.green : Color.red;
            Handles.DrawLine(startPos, endPos, 2f);

            Handles.DrawWireCube(endPos, Vector3.one * 0.5f);

            Handles.Label((startPos + endPos) / 2f, hasLoS ? $"CAN SEE ({distance})" : $"SIGHT BLOCKED ({distance})");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (Application.isPlaying)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Runtime Status", EditorStyles.boldLabel);
                bool isActive = TryGetActiveAction((Ranged)target, out RangedCombatAction action);
                EditorGUILayout.LabelField("Target", isActive && action.Target != null ? "Active" : "None");
                EditorGUILayout.LabelField("Movement", isActive && action.Player.Movement != null ? "Linked" : "Disconnected");
            }
        }
    }
}