using LlamAcademy.LlamaScape.UI;
using UnityEngine;

namespace LlamAcademy.LlamaScape
{
    public interface IInteractable
    {
        public int InteractionRate { get; }
        public int Priority { get; }
        public void Interact();
        public ContextAction[] GetContextActions();
        public Vector3 WorldPosition { get; }
        public int GetInstanceID();

        public static int LOWEST_PRIORITY = -1;
        public static int DEFAULT_PRIORITY = 1;
        public static int HIGH_PRIORITY = 10;
    }
}
