#if UNITY_EDITOR
using UnityEditor;
#endif
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Items
{
    [CreateAssetMenu(fileName = "Item", menuName = "Items/Item")]
    public class ItemSO : ScriptableObject
    {
        /// <summary>
        /// Do not modify this value. Set by editor tool only.
        /// </summary>
        [field: SerializeField] public int Id { get; set; }
        [field: SerializeField] public string Name { get; private set; } = "Item";
        [field: SerializeField] public ItemTypeSO ItemType { get; private set; }
        [field: SerializeField] public StackCountMap[] StackCountMaps { get; private set; }
        [field: SerializeField] public bool IsStackable { get; private set; }
        [field: SerializeField] public int Count { get; private set; } = 1;
        [field: SerializeField] public bool IsDroppable { get; private set; } = true;
        [field: SerializeField] public EquipmentSlot EquipSlot { get; private set; }
        [field: SerializeField] public int GoldValue { get; private set; }
        [field: SerializeField] public int GatherExperience { get; private set; } = 25;
        [field: SerializeField] public string ToolAnimationParameter { get; private set; }
        // default for equippable stuff
        [SerializeField] private ActionDefinition[] ContextActions =
        {
            new("Wield {0}", ContextAction.DEFAULT_WALK_PRIORITY + 1, ActionDefinition.ActionType.Equip),
            new("Use {0}", ContextAction.DEFAULT_WALK_PRIORITY, ActionDefinition.ActionType.Use),
            new("Drop {0}", ContextAction.DEFAULT_WALK_PRIORITY - 1, ActionDefinition.ActionType.Drop),
            new("Examine {0}", ContextAction.DEFAULT_WALK_PRIORITY - 2, ActionDefinition.ActionType.Examine),
            new("Cancel", ContextAction.DEFAULT_CANCEL_PRIORITY, ActionDefinition.ActionType.Cancel),
        };

        [SerializeField] private ActionDefinition[] WornContextActions =
        {
            new ("Unequip {0}", ContextAction.DEFAULT_WALK_PRIORITY, ActionDefinition.ActionType.Unequip),
            new ("Examine {0}", ContextAction.DEFAULT_WALK_PRIORITY - 1, ActionDefinition.ActionType.Examine),
            new ("Cancel", ContextAction.DEFAULT_WALK_PRIORITY - 2, ActionDefinition.ActionType.Cancel),
        };
        [field: SerializeField] public string ExamineText { get; private set; } = "A thing!";


        public Sprite DisplaySprite
        {
            get
            {
                StackCountMap map = GetLargestMatchingStackCountMap();

                return map?.Icon;
            }
        }

        public GameObject GroundPrefab
        {
            get
            {
                StackCountMap map = GetLargestMatchingStackCountMap();

                return map?.GroundPrefab;
            }
        }

        /// <summary>
        /// The actions offered while this item is in the inventory.
        /// </summary>
        public ContextAction[] GetContextActions()
        {
            return ToContextActions(ContextActions);
        }

        /// <summary>
        /// The actions offered while this item is worn.
        /// </summary>
        public ContextAction[] GetWornContextActions()
        {
            return ToContextActions(WornContextActions);
        }

        /// <summary>
        /// The highest-priority inventory action, run on left click and shown on hover. False when the item has none.
        /// </summary>
        public bool TryGetDefaultContextAction(out ContextAction action)
        {
            return ContextAction.TryGetHighestPriority(GetContextActions(), out action);
        }

        /// <summary>
        /// The highest-priority worn action, shown on hover. False when the item has none.
        /// </summary>
        public bool TryGetDefaultWornContextAction(out ContextAction action)
        {
            return ContextAction.TryGetHighestPriority(GetWornContextActions(), out action);
        }

        public virtual void Use()
        {
            Debug.Log($"Use {Name}. Probably raise an event here");
        }

        public virtual void Examine()
        {
            Debug.Log(ExamineText);
        }

        public virtual void Interact()
        {
            Debug.LogWarning($"Interact {Name}...probably not valid?");
        }

        public virtual void Equip()
        {
            Bus<EquipItemRequestEvent>.Raise(new EquipItemRequestEvent(this));
        }

        public virtual void Unequip()
        {
            Bus<UnequipItemRequestEvent>.Raise(new UnequipItemRequestEvent(this));
        }

        public virtual void Drop()
        {
            Bus<DropItemRequestEvent>.Raise(new DropItemRequestEvent(this));
        }

        public virtual void Destroy()
        {
            Debug.Log($"Destroy {Name}");
        }

        public void Consume(int count)
        {
            Count = Mathf.Clamp(Count - count, 0, Count);
            if (Count == 0)
            {
                Unequip();
            }
        }

        public void Combine(int count)
        {
            Count = Mathf.Clamp(Count + count, Count, int.MaxValue);
        }

        private StackCountMap GetLargestMatchingStackCountMap()
        {
            StackCountMap largestMatchingMap = null;
            foreach (StackCountMap map in StackCountMaps)
            {
                if (largestMatchingMap == null)
                {
                    largestMatchingMap = map;
                    continue;
                }

                if (Count <= map.MaxCount && Count > largestMatchingMap.MaxCount)
                {
                    largestMatchingMap = map;
                }
            }

            return largestMatchingMap;
        }

        private ContextAction[] ToContextActions(ActionDefinition[] definitions)
        {
            ContextAction[] contextActions = new ContextAction[definitions.Length];

            for (int i = 0; i < definitions.Length; i++)
            {
                ActionDefinition definition = definitions[i];
                contextActions[i] = new ContextAction(
                    string.Format(definition.Text, UIUtils.Highlight(Name)),
                    GetActionDelegate(definition.Action),
                    InteractionType.ImmediatelyExecute,
                    definition.Priority
                );
            }

            return contextActions;
        }

        private System.Action GetActionDelegate(ActionDefinition.ActionType actionType)
        {
            switch (actionType)
            {
                case ActionDefinition.ActionType.Examine:
                    return Examine;
                case ActionDefinition.ActionType.Use:
                    return Use;
                case ActionDefinition.ActionType.Interact:
                    return Interact;
                case ActionDefinition.ActionType.Equip:
                    return Equip;
                case ActionDefinition.ActionType.Unequip:
                    return Unequip;
                case ActionDefinition.ActionType.Drop:
                    return Drop;
                case ActionDefinition.ActionType.Destroy:
                    return Destroy;
                case ActionDefinition.ActionType.Cancel:
                    return Cancel;
                case ActionDefinition.ActionType.DoNothing:
                default:
                    return DoNothing;
            }
        }

        /// <summary>
        /// Cancelling has no effect on the item; the menu that offered it closes itself.
        /// </summary>
        private static void Cancel() {}

        private void DoNothing()
        {
            Debug.LogWarning($"{Name} has an action configured with the 'DoNothing' action type. This seems unusual.");
        }

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
        public static void RegisterConverters()
        {
            ConverterGroup group = new("Count to Sprite");
            group.AddConverter((ref ItemSO item) => item.DisplaySprite);
            ConverterGroups.RegisterConverterGroup(group);
        }

        [System.Serializable]
        public class StackCountMap
        {
            [field: SerializeField] public Sprite Icon { get; private set; }
            [field: SerializeField] public GameObject GroundPrefab { get; private set; }
            [field: SerializeField] public int MaxCount { get; private set; }
        }

        /// <summary>
        /// Context action that we can assign in the Inspector. Each Action is bound to a known function.
        /// The item method named by its ActionType, with "{0}" in the text replaced by the highlighted item name.
        /// </summary>
        [System.Serializable]
        public class ActionDefinition
        {
            [field: SerializeField] public string Text { get; private set; } = "Use";
            [field: SerializeField] public int Priority { get; private set; } = ContextAction.DEFAULT_WALK_PRIORITY;
            [field: SerializeField] public ActionType Action { get; private set; } = ActionType.Use;

            public ActionDefinition()
            {
            }

            public ActionDefinition(string text, int priority, ActionType action)
            {
                Text = text;
                Priority = priority;
                Action = action;
            }

            public enum ActionType
            {
                DoNothing,
                Examine,
                Use,
                Interact,
                Equip,
                Unequip,
                Drop,
                Destroy,
                Cancel
            }
        }
    }
}
