using System;
using System.Collections.Generic;
using System.Linq;

namespace LlamAcademy.LlamaScape.UI
{
    public static class ContextMenuEntries
    {
        public const int MAX_DISPLAYED_OPTION_COUNT = 99;

        /// <summary>
        /// Builds the world context menu entries, sorted by action priority. The first entry is the left-click action.
        /// Interactables MUST already be sorted by Interactable priority.
        /// </summary>
        public static List<ContextMenuEntry> Build(IInteractable[] interactables, Action walkAction = null,
            Action cancelAction = null)
        {
            List<ContextMenuEntry> entries = new();
            if (interactables != null)
            {
                foreach (IInteractable interactable in interactables)
                {
                    foreach (ContextAction action in interactable.GetContextActions())
                    {
                        entries.Add(new ContextMenuEntry(action, interactable, ContextMenuEntry.EntryType.Interactable));
                    }
                }
            }

            entries.Add(new ContextMenuEntry(
                new ContextAction("Walk Here", walkAction, InteractionType.ImmediatelyExecute,
                    ContextAction.DEFAULT_WALK_PRIORITY),
                null,
                ContextMenuEntry.EntryType.Walk
            ));
            entries.Add(new ContextMenuEntry(
                new ContextAction("Cancel", cancelAction, InteractionType.ImmediatelyExecute,
                    ContextAction.DEFAULT_CANCEL_PRIORITY),
                null,
                ContextMenuEntry.EntryType.Cancel
            ));

            return entries.OrderByDescending(entry => entry.Action.Priority).ToList();
        }

        /// <summary>
        /// Formats the hover text, e.g. "Pick up Bones / 2 more options". Cancel is not counted.
        /// </summary>
        public static string FormatHoverText(List<ContextMenuEntry> entries)
        {
            if (entries.Count == 0)
            {
                return string.Empty;
            }

            int otherOptionCount = entries.Count(entry => entry.Type != ContextMenuEntry.EntryType.Cancel) - 1;
            if (otherOptionCount <= 0)
            {
                return entries[0].Action.Text;
            }

            string count = otherOptionCount > MAX_DISPLAYED_OPTION_COUNT
                ? $"{MAX_DISPLAYED_OPTION_COUNT}+"
                : otherOptionCount.ToString();
            string noun = otherOptionCount == 1 ? "option" : "options";

            return $"{entries[0].Action.Text} / {count} more {noun}";
        }
    }
}
