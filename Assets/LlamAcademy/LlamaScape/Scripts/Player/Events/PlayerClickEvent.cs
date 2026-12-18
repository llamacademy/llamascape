using LlamAcademy.LlamaScape.EventBus;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Player.Events
{
    public readonly struct PlayerClickEvent : IEvent
    {
        /// <summary>
        /// In the event of this being a UI event, the HitObjects will be null.
        /// Use IPanel.Pick() to find the relevant object hit
        /// </summary>
        public IInteractable[] HitObjects { get; }
        public Vector2 ScreenPosition { get; }
        public Vector3 WorldPosition { get; }
        public MouseButton MouseButton { get; }

        public PlayerClickEvent(IInteractable[] hitObjects, Vector2 screenPosition, Vector3 worldPosition, MouseButton mouseButton)
        {
            HitObjects = hitObjects;
            ScreenPosition = screenPosition;
            MouseButton = mouseButton;
            WorldPosition = worldPosition;
        }
    }
}
