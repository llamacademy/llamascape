using System;

namespace LlamAcademy.LlamaScape.UI
{
    [Serializable]
    public readonly struct ContextAction
    {
        public const int DEFAULT_WALK_PRIORITY = 10;
        public const int DEFAULT_CANCEL_PRIORITY = 0;

        public readonly string Text;
        public readonly Action Action;
        public readonly int Priority;
        public readonly InteractionType InteractionType;
        public readonly InteractionVerbSO Verb;

        /// <param name="verb">What the action means to the skill system. Null for actions no skill should handle,
        /// such as Examine or Pick up.</param>
        public ContextAction(string text, Action action, InteractionType interactionType, int priority,
            InteractionVerbSO verb = null)
        {
            Text = text;
            Action = action;
            Priority = priority;
            InteractionType = interactionType;
            Verb = verb;
        }

        public static bool TryGetHighestPriority(ContextAction[] actions, out ContextAction action)
        {
            action = default;
            if (actions == null || actions.Length == 0)
            {
                return false;
            }

            action = actions[0];
            for (int i = 1; i < actions.Length; i++)
            {
                if (actions[i].Priority > action.Priority)
                {
                    action = actions[i];
                }
            }

            return true;
        }
    }
}
