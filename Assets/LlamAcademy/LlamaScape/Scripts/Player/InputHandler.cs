using System;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Pathfinding;
using LlamAcademy.LlamaScape.Player.Events;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Player
{
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] private LayerMask InteractableLayers;
        [SerializeField] private float InteractableCastTolerance = 0.1f;
        [SerializeField] private Camera Camera;
        [SerializeField] private CinemachineOrbitalFollow OrbitalCameraControl;
        [SerializeField] private float KeyboardRotationSensitivity = 10f;
        [SerializeField] private float MouseRotationSensitivity = 5f;
        [SerializeField] private float ZoomSensitivity = 1f;
        [SerializeField] private Vector2 ZoomBounds = new(5, 20);
        [SerializeField] private GameObject HoverTileHighlight;
        [SerializeField] private float HoverHighlightVerticalOffset = 0.5f;
        [SerializeField] private GridNavMesh Grid;

        private RaycastHit[] RaycastHits = new RaycastHit[255];
        private List<IInteractable> HitInteractables = new();
        private List<IInteractable> HoveredInteractables = new();
        private bool IsHoveringWorld;
        private LayerMask GroundLayer;

        private RaycastHitPriorityComparer PriorityComparer = new();

        private void Awake()
        {
            GroundLayer = LayerMask.GetMask("Ground");
        }

        private void Update()
        {
            bool isLeftClick = Mouse.current.leftButton.wasReleasedThisFrame;
            bool isRightClick = Mouse.current.rightButton.wasReleasedThisFrame;
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray screenRay = Camera.ScreenPointToRay(mousePosition);

            bool isPointerOverUI = EventSystem.current.IsPointerOverGameObject();
            HitInteractables.Clear();
            int hits = isPointerOverUI ? 0 : BoxCastInteractables(screenRay);

            if (isPointerOverUI)
            {
                if (isLeftClick || isRightClick)
                {
                    Bus<PlayerClickEvent>.Raise(new PlayerClickEvent(null, mousePosition, Vector3.zero,
                        isLeftClick ? MouseButton.LeftMouse : MouseButton.RightMouse));
                }
            }
            else if ((isLeftClick || isRightClick) && hits > 0)
            {
                Bus<PlayerClickEvent>.Raise(new PlayerClickEvent(HitInteractables.ToArray(), mousePosition,
                    RaycastHits[0].point, isLeftClick ? MouseButton.LeftMouse : MouseButton.RightMouse));
            }

            UpdateHoverTarget(hits > 0);

            if (HoverTileHighlight != null && Physics.Raycast(screenRay, out RaycastHit hit, float.MaxValue, GroundLayer))
            {
                // tile highlights are very thin, need to be positioned up half a unit to vertically center on the tile.
                HoverTileHighlight.transform.position = Grid.GetCellCenter(Grid.GetCoordinates(hit.point));
                HoverTileHighlight.transform.position += Vector3.up * HoverHighlightVerticalOffset;
            }

            if (Mouse.current.middleButton.isPressed)
            {
                HandleMouseInput();
            }
            else
            {
                HandleKeyboardInput();
            }

            HandleZoom();
        }

        private void HandleZoom()
        {
            OrbitalCameraControl.Radius = Mathf.Clamp(
                OrbitalCameraControl.Radius - Mouse.current.scroll.y.value * ZoomSensitivity,
                ZoomBounds.x,
                ZoomBounds.y
            );
        }

        private void HandleMouseInput()
        {
            OrbitalCameraControl.VerticalAxis.Value = OrbitalCameraControl.VerticalAxis.ClampValue(
                OrbitalCameraControl.VerticalAxis.Value
                    - Mouse.current.delta.value.y * MouseRotationSensitivity
            );
            OrbitalCameraControl.HorizontalAxis.Value = OrbitalCameraControl.HorizontalAxis.ClampValue(
                OrbitalCameraControl.HorizontalAxis.Value
                + Mouse.current.delta.value.x * MouseRotationSensitivity
            );
        }

        private void HandleKeyboardInput()
        {
            Vector2 keyboardMovement = Vector2.zero;
            if (Keyboard.current.downArrowKey.isPressed)
            {
                keyboardMovement += Vector2.down;
            }
            if (Keyboard.current.upArrowKey.isPressed)
            {
                keyboardMovement += Vector2.up;
            }
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                keyboardMovement += Vector2.right;
            }
            if (Keyboard.current.rightArrowKey.isPressed)
            {
                keyboardMovement += Vector2.left;
            }

            keyboardMovement *= Time.deltaTime * KeyboardRotationSensitivity;

            OrbitalCameraControl.HorizontalAxis.Value += keyboardMovement.x;
            OrbitalCameraControl.VerticalAxis.Value =
                OrbitalCameraControl.VerticalAxis.ClampValue(
                    OrbitalCameraControl.VerticalAxis.Value
                        + keyboardMovement.y
                );
        }

        /// <summary>
        /// Fills HitInteractables sorted by Interactable priority. Returns the total hit count, including the ground.
        /// </summary>
        private int BoxCastInteractables(Ray ray)
        {
            int hits = Physics.BoxCastNonAlloc(
                ray.origin,
                Vector3.one * InteractableCastTolerance,
                ray.direction,
                RaycastHits,
                Camera.transform.rotation,
                float.MaxValue,
                InteractableLayers
            );
            Array.Sort(RaycastHits, 0, hits, PriorityComparer);

            for (int i = 0; i < hits; i++)
            {
                if (RaycastHits[i].transform.TryGetComponent(out IInteractable interactable))
                {
                    HitInteractables.Add(interactable);
                }
            }

            return hits;
        }

        /// <summary>
        /// Raises a HoverTargetChangedEvent if what is under the mouse changed since last frame.
        /// </summary>
        private void UpdateHoverTarget(bool isOverWorld)
        {
            if (isOverWorld == IsHoveringWorld && HasSameInteractables(HitInteractables, HoveredInteractables))
            {
                return;
            }

            IsHoveringWorld = isOverWorld;
            HoveredInteractables.Clear();
            HoveredInteractables.AddRange(HitInteractables);
            Bus<HoverTargetChangedEvent>.Raise(new HoverTargetChangedEvent(HoveredInteractables.ToArray(), isOverWorld));
        }

        private static bool HasSameInteractables(List<IInteractable> a, List<IInteractable> b)
        {
            if (a.Count != b.Count)
            {
                return false;
            }

            for (int i = 0; i < a.Count; i++)
            {
                if (!ReferenceEquals(a[i], b[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private struct RaycastHitPriorityComparer : IComparer<RaycastHit>
        {
            public int Compare(RaycastHit a, RaycastHit b)
            {
                if (a.collider == null && b.collider == null) return 0;
                if (a.collider == null && b.collider != null) return 1;
                if (a.collider != null && b.collider == null) return -1;

                IInteractable aInteractable = a.collider.GetComponent<IInteractable>();
                IInteractable bInteractable = b.collider.GetComponent<IInteractable>();

                if (aInteractable == null && bInteractable == null) return 0;
                if (aInteractable == null && bInteractable != null) return 1;
                if (aInteractable != null && bInteractable == null) return -1;

                return aInteractable.Priority - bInteractable.Priority;
            }
        }
    }
}
