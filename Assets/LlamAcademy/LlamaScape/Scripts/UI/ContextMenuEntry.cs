namespace LlamAcademy.LlamaScape.UI
{
    public readonly struct ContextMenuEntry
    {
        public readonly ContextAction Action;
        public readonly IInteractable Interactable;
        public readonly EntryType Type;

        public ContextMenuEntry(ContextAction action, IInteractable interactable, EntryType type)
        {
            Action = action;
            Interactable = interactable;
            Type = type;
        }

        public enum EntryType
        {
            Interactable,
            Walk,
            Cancel
        }
    }
}
