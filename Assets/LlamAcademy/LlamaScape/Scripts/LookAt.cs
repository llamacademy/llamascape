using UnityEngine;

namespace LlamAcademy.LlamaScape
{
    /// <summary>
    /// Rotates the agent at a constant speed toward its Look target, or its travel direction when it has none.
    /// </summary>
    public class LookAt : MonoBehaviour
    {
        [SerializeField] private float TurnSpeed = 300;

        private Transform LookTarget;
        private Quaternion DesiredRotation;

        private void OnEnable()
        {
            DesiredRotation = transform.rotation;
        }

        public void SetLookTarget(Transform lookTarget)
        {
            LookTarget = lookTarget;
        }

        public void ClearLookTarget()
        {
            LookTarget = null;
        }

        /// <summary>
        /// Ignored while a Look target is set.
        /// </summary>
        public void SetTravelDirection(Vector3 direction)
        {
            if (LookTarget != null) return;

            SetDesiredDirection(direction);
        }

        private void SetDesiredDirection(Vector3 direction)
        {
            direction.y = 0;
            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            DesiredRotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        private void Update()
        {
            if (LookTarget != null)
            {
                SetDesiredDirection(LookTarget.position - transform.position);
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, DesiredRotation, TurnSpeed * Time.deltaTime);
        }
    }
}
