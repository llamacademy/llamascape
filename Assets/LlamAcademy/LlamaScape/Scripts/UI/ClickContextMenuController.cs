using System;
using System.Collections.Generic;
using System.Linq;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public class ClickContextMenuController : MonoBehaviour
    {
        private PanelRenderer PanelRenderer;
        private VisualElement RootElement;
        private VisualElement ClickContextMenu;
        private VisualElement ContentContainer;

        private Vector2 LastKnownMousePosition;

        public static bool IsContextMenuOpen { get; private set; }

        private void Awake()
        {
            PanelRenderer = GetComponent<PanelRenderer>();
        }

        private void OnEnable()
        {
            PanelRenderer.RegisterUIReloadCallback(HandleUIReload);
        }

        private void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            RootElement = rootElement;
            ClickContextMenu = rootElement.Q("context-menu");
            ContentContainer = ClickContextMenu.Q("context-menu__content");
            ClickContextMenu.RegisterCallback<GeometryChangedEvent>(HandleClickContextMenuGeometryChange);
        }

        private void HandleClickContextMenuGeometryChange(GeometryChangedEvent evt)
        {
            // GeometryChangedEvent also fires when content is cleared on close and
            // on window resizes while closed; only react while the menu is open.
            if (!IsContextMenuOpen)
            {
                return;
            }

            ClickContextMenu.schedule.Execute(() =>
            {
                // A close (or another right-click) can land between scheduling this
                // and running it a frame later. Bail if we are no longer open.
                if (!IsContextMenuOpen)
                {
                    return;
                }

                PositionContextMenu();
                // Reveal only after the final position is applied.
                ClickContextMenu.style.visibility = Visibility.Visible;
            }).ExecuteLater(0);
        }

        private void PositionContextMenu()
        {
            Vector2 anchor = UIElementUtils.GetAnchorPosition(
                LastKnownMousePosition,
                ClickContextMenu,
                RootElement,
                clampToBounds: true
            );
            ClickContextMenu.style.left = anchor.x;
            ClickContextMenu.style.top = anchor.y;
        }

        private void Start()
        {
            Bus<PlayerClickEvent>.OnEvent += HandlePlayerClick;
        }

        private void OnDisable()
        {
            Bus<PlayerClickEvent>.OnEvent -= HandlePlayerClick;
            PanelRenderer.UnregisterUIReloadCallback(HandleUIReload);
        }

        private void HandlePlayerClick(PlayerClickEvent evt)
        {
            if (evt.MouseButton != MouseButton.RightMouse)
            {
                CloseMenu();
                return;
            }

            // UI element hit
            if (evt.HitObjects == null && EventSystem.current.IsPointerOverGameObject())
            {
                // UI canvases start vertically opposite of where mouse position is read, so need to flip it.
                // Runtime panel utils should handle any canvas scaling
                LastKnownMousePosition = RuntimePanelUtils.ScreenToPanel(RootElement.panel, new Vector2(
                    evt.ScreenPosition.x,
                    Screen.height - evt.ScreenPosition.y
                ));
                VisualElement mousedOverElement = FindItemElement(RootElement.panel.Pick(LastKnownMousePosition));

                // if we right clicked an item we care about...
                if (mousedOverElement != null && mousedOverElement.dataSource is ItemSO item)
                {
                    ContextAction[] actions;
                    // If the name is an integer index, that means we're on the inventory panel
                    if (int.TryParse(mousedOverElement.name, out _))
                    {
                        actions = item.GetContextActions();
                    }
                    else
                    {
                        // otherwise we'll assume it's the worn equipment panel and we should show the worn equipment actions instead!
                        actions = item.GetWornContextActions();
                    }

                    ItemContextActions itemContextActions = new(1, item, actions);

                    ResetClickContextMenu();

                    foreach (ContextAction action in OrderByPriority(itemContextActions.Actions))
                    {
                        ContextMenuLineItem contextActions = new();
                        contextActions.dataSource = action;
                        contextActions.RegisterCallback<ClickEvent>((_) => HandleUIActionClick(item, action));
                        ContentContainer.Add(contextActions);
                    }

                    SetContextMenuOpen(true);
                    // Best-effort placement on the click frame so a re-click pops
                    // straight to the new location; the deferred handler refines the
                    // clamp once the new size settles.
                    PositionContextMenu();
                }
            }
            else if (evt.HitObjects != null)
            {
                ResetClickContextMenu();

                foreach (ContextMenuEntry entry in ContextMenuEntries.Build(evt.HitObjects, () => WalkTo(evt), CloseMenu))
                {
                    ContextMenuLineItem contextActions = new();
                    contextActions.dataSource = entry.Action;
                    contextActions.RegisterCallback<ClickEvent>((_) => HandleEntryClick(entry));
                    ContentContainer.Add(contextActions);
                }

                LastKnownMousePosition = RuntimePanelUtils.ScreenToPanel(
                    RootElement.panel, 
                    new Vector2(
                        evt.ScreenPosition.x,
                        Screen.height - evt.ScreenPosition.y
                    )
                );
                SetContextMenuOpen(true);
                // Best-effort placement on the click frame; deferred handler refines.
                PositionContextMenu();
            }
        }

        /// <summary>
        /// Panel.Pick returns the deepest pickable element, which for components like InventoryItem is a child
        /// that carries neither the bound ItemSO nor the slot index name. Walks up to the element that owns the item.
        /// </summary>
        private static VisualElement FindItemElement(VisualElement picked)
        {
            VisualElement current = picked;
            while (current != null && current.dataSource is not ItemSO)
            {
                current = current.parent;
            }

            return current ?? picked;
        }

        private void HandleUIActionClick(ItemSO item, ContextAction action)
        {
            Bus<UICommandIssuedEvent>.Raise(new UICommandIssuedEvent(item, action));
            CloseMenu();
        }

        private void ResetClickContextMenu()
        {
            // Fresh open (menu was closed): keep it unpainted until the deferred
            // positioning runs, so it never flashes at a stale/default location or
            // the wrong size while the data bindings populate. On a re-click the menu
            // stays visible and simply pops to the new location.
            if (!IsContextMenuOpen)
            {
                ClickContextMenu.style.visibility = Visibility.Hidden;
            }

            ClickContextMenu.pickingMode = PickingMode.Position;
            ContentContainer.Clear();
        }

        /// <summary>
        /// Simulates a left click on empty ground at the right-clicked point.
        /// </summary>
        private void WalkTo(PlayerClickEvent originalEvent)
        {
            Bus<PlayerClickEvent>.Raise(
                new PlayerClickEvent(
                    Array.Empty<IInteractable>(),
                    originalEvent.ScreenPosition,
                    originalEvent.WorldPosition,
                    MouseButton.LeftMouse
                )
            );
            CloseMenu();
        }

        private void CloseMenu()
        {
            // Clear the flag first so the GeometryChangedEvent from clearing content
            // is ignored by the handler's guard rather than scheduling a stray reveal.
            SetContextMenuOpen(false);
            ClickContextMenu.style.visibility = Visibility.Hidden;
            ClickContextMenu.pickingMode = PickingMode.Ignore;
            ContentContainer.Clear();
        }

        /// <summary>
        /// Raises a ContextMenuToggledEvent when the open state changes.
        /// </summary>
        private void SetContextMenuOpen(bool isOpen)
        {
            if (IsContextMenuOpen == isOpen)
            {
                return;
            }

            IsContextMenuOpen = isOpen;
            Bus<ContextMenuToggledEvent>.Raise(new ContextMenuToggledEvent(isOpen));
        }

        private void HandleEntryClick(ContextMenuEntry entry)
        {
            if (entry.Type == ContextMenuEntry.EntryType.Interactable)
            {
                HandleActionClick(entry.Interactable, entry.Action);
            }
            else
            {
                entry.Action.Action();
            }
        }

        private void HandleActionClick(IInteractable interactable, ContextAction action)
        {
            Bus<UICommandIssuedEvent>.Raise(new UICommandIssuedEvent(interactable, action));
            CloseMenu();
        }

        private static IEnumerable<ContextAction> OrderByPriority(ContextAction[] actions)
        {
            return actions.OrderByDescending(action => action.Priority);
        }

        private readonly struct ItemContextActions
        {
            public int Priority { get; }
            public ItemSO Item { get; }
            public ContextAction[] Actions { get; }

            public ItemContextActions(int priority, ItemSO item, ContextAction[] actions)
            {
                Priority = priority;
                Item = item;
                Actions = actions;
            }
        }
    }
}
