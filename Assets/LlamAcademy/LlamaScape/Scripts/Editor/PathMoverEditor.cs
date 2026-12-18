using UnityEditor;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Editor
{
    [CustomEditor(typeof(PathMover))]
    [CanEditMultipleObjects]
    public class PathMoverEditor : UnityEditor.Editor
    {
        private GUIStyle MovingLabelStyle;
        private GUIStyle NotMovingLabelStyle;

        private void OnEnable()
        {
            MovingLabelStyle = new GUIStyle()
            {
                normal = new GUIStyleState()
                {
                    textColor = Color.darkBlue
                },
                fontSize = 16
            };
            NotMovingLabelStyle = new GUIStyle()
            {
                normal = new GUIStyleState()
                {
                    textColor = Color.darkRed
                },
                fontSize = 16
            };
        }

        private void OnSceneGUI()
        {
            if (target is not PathMover mover) return;

            Handles.color = Color.grey;
            Handles.DrawWireCube(mover.ConvertGridPositionToWorldPosition(mover.CurrentTile), Vector3.one);

            Handles.color = Color.cyan;
            if (Application.isPlaying)
            {
                Vector3[] linePositions = mover.GetRemainingPathWorldPositions();

                if (linePositions.Length > 1)
                {
                    for (int i = 1; i < linePositions.Length - 1; i++)
                    {
                        Handles.DrawLine(linePositions[i-1], linePositions[i]);
                    }
                }

                if (mover.TryGetDestinationWorldPosition(out Vector3 destinationWorldPosition))
                {
                    Handles.color = Color.darkOrchid;
                    Handles.DrawWireCube(destinationWorldPosition, Vector3.one);
                }
            }
            if (Application.isPlaying && mover.TryGetDestinationWorldPosition(out _))
            {
                Handles.Label(mover.transform.position, mover.CurrentTile.ToString(), MovingLabelStyle);
            }
            else
            {
                Handles.Label(mover.transform.position,
                    mover.ConvertWorldPositionToGridPosition(mover.transform.position).ToString(), NotMovingLabelStyle);
            }
        }
    }
}
