using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Tagger.Core.DragDrop.DragDropContexts;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;

namespace Tagger.Desktop.DragDrop
{
    public static class DragDropHelper
    {
        public static readonly AttachedProperty<IDragSourceHandler> DragSourceProperty =
            AvaloniaProperty.RegisterAttached<Control, IDragSourceHandler>("DragSource", typeof(DragDropHelper));

        public static readonly AttachedProperty<IDropTargetHandler> DropTargetProperty =
            AvaloniaProperty.RegisterAttached<Control, IDropTargetHandler>("DropTarget", typeof(DragDropHelper));

        private static readonly ConditionalWeakTable<Control, DragState> _states = [];

        static DragDropHelper()
        {
            DragSourceProperty.Changed.AddClassHandler<Control>(OnDragSourceChanged);
            DropTargetProperty.Changed.AddClassHandler<Control>(OnDropTargetChanged);
        }

        public static IDragSourceHandler GetDragSource(Control control) => control.GetValue(DragSourceProperty);
        public static void SetDragSource(Control control, IDragSourceHandler handler) => control.SetValue(DragSourceProperty, handler);

        public static IDropTargetHandler GetDropTarget(Control control) => control.GetValue(DropTargetProperty);
        public static void SetDropTarget(Control control, IDropTargetHandler handler) => control.SetValue(DropTargetProperty, handler);

        #region Drag
        private static void OnDragSourceChanged(Control control, AvaloniaPropertyChangedEventArgs e)
        {
            control.RemoveHandler(InputElement.PointerPressedEvent, OnPointerPressed);
            control.RemoveHandler(InputElement.PointerMovedEvent, OnPointerMoved);
            control.RemoveHandler(InputElement.PointerReleasedEvent, OnPointerReleased);
            control.RemoveHandler(InputElement.PointerCaptureLostEvent, OnPointerReleased);

            if (e.NewValue is IDragSourceHandler)
            {
                control.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, Avalonia.Interactivity.RoutingStrategies.Tunnel);
                control.AddHandler(InputElement.PointerMovedEvent, OnPointerMoved, Avalonia.Interactivity.RoutingStrategies.Tunnel);
                control.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased, Avalonia.Interactivity.RoutingStrategies.Tunnel);
                control.AddHandler(InputElement.PointerCaptureLostEvent, OnPointerCaptureLost, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            }
            else if (_states.TryGetValue(control, out var state))
            {
                state.Reset();
            }
        }

        private static void OnPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is not Control control || !e.Properties.IsLeftButtonPressed) return;

            var item = FindItemUnderCursor(e.Source as Visual);
            if (item is null) return;

            bool isPending = false;
            bool hasModifiers = e.KeyModifiers.HasFlag(KeyModifiers.Control)
                || e.KeyModifiers.HasFlag(KeyModifiers.Shift);

            var listBoxItem = (e.Source as Visual).FindAncestorOfType<ListBoxItem>(includeSelf: true);
            if (listBoxItem is not null && !hasModifiers)
            {
                if (!listBoxItem.IsSelected || GetSelectedItems(control).Count() > 1)
                {
                    isPending = true;
                    e.Handled = true;
                }
            }

            if (_states.TryGetValue(control, out var state))
            {
                state.DragStartPoint = e.GetPosition(null);
                state.PressedArgs = e;
                state.PressedItem = item;
                state.PendingSelectionItem = isPending ? listBoxItem : null;
                state.SelectedItemsSnapshot = [.. GetSelectedItems(control)];
            }
            else
            {
                _states.Add(control, new DragState
                {
                    DragStartPoint = e.GetPosition(null),
                    PressedArgs = e,
                    PressedItem = item,
                    PendingSelectionItem = isPending ? listBoxItem : null,
                    SelectedItemsSnapshot = [.. GetSelectedItems(control)]
                });
            }
        }

        private static async void OnPointerMoved(object? sender, PointerEventArgs e)
        {
            if (sender is not Control control || !_states.TryGetValue(control, out var state) || !state.DragStartPoint.HasValue)
                return;

            if (!e.Properties.IsLeftButtonPressed)
            {
                state.Reset();
                return;
            }

            e.Handled = true;

            var currentPos = e.GetPosition(null);
            if (Math.Abs(currentPos.X - state.DragStartPoint.Value.X) < 5 &&
                Math.Abs(currentPos.Y - state.DragStartPoint.Value.Y) < 5)
                return;

            var handler = GetDragSource(control);
            if (handler is null)
            {
                state.Reset();
                return;
            }

            var context = new DragStartContext
            {
                SourceItem = state.PressedItem,
                SelectedItems = [.. state.SelectedItemsSnapshot],
            };

            var triggerArgs = state.PressedArgs;
            state.Reset();

            handler.StartDrag(context);

            if (!context.CanStart || context.Data is null) return;

            var dataTransfer = new DataTransfer();
            dataTransfer.Add(DataTransferItem.Create(DragDataFormats.InternalPackage, context.Data));

            await Avalonia.Input.DragDrop.DoDragDropAsync(triggerArgs, dataTransfer, DragDropEffects.Link);
        }

        private static void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (sender is not Control control || !_states.TryGetValue(control, out var state) || state is null) return;

            if (state.PendingSelectionItem is { } pendingItem && control is ListBox listBox)
            {
                listBox.SelectedItems?.Clear();
                listBox.SelectedItems?.Add(pendingItem.DataContext);
                pendingItem.Focus();
            }

            state.Reset();
        }

        private static void OnPointerCaptureLost(object? sender, PointerReleasedEventArgs e)
        {
            if (sender is not Control control || !_states.TryGetValue(control, out var state) || state is null) return;
            state.Reset();
        }
        #endregion

        #region Drop
        private static void OnDropTargetChanged(Control control, AvaloniaPropertyChangedEventArgs e)
        {
            Avalonia.Input.DragDrop.SetAllowDrop(control, false);
            control.RemoveHandler(Avalonia.Input.DragDrop.DragOverEvent, OnDragOver);
            control.RemoveHandler(Avalonia.Input.DragDrop.DropEvent, OnDrop);

            if (e.NewValue is IDropTargetHandler)
            {
                Avalonia.Input.DragDrop.SetAllowDrop(control, true);
                control.AddHandler(Avalonia.Input.DragDrop.DragOverEvent, OnDragOver);
                control.AddHandler(Avalonia.Input.DragDrop.DropEvent, OnDrop);
            }
        }

        private static void OnDragOver(object? sender, DragEventArgs e)
        {
            if (sender is not Control control || GetDropTarget(control) is not { } handler)
                return;

            var context = BuildDropContext(control, e);
            handler.DragOver(context);

            e.DragEffects = context.CanDrop ? DragDropEffects.Link : DragDropEffects.None;
        }

        private static async void OnDrop(object? sender, DragEventArgs e)
        {
            if (sender is not Control control || GetDropTarget(control) is not { } handler)
                return;

            var context = BuildDropContext(control, e);
            await handler.Drop(context);
        }

        private static DropContext BuildDropContext(Control control, DragEventArgs e)
        {
            object? internalData = e.DataTransfer.Contains(DragDataFormats.InternalPackage)
                ? e.DataTransfer.TryGetValue(DragDataFormats.InternalPackage)
                : null;

            var externalPaths = new List<string>();
            if (e.DataTransfer.TryGetFiles() is { } storageItems)
            {
                foreach (var item in storageItems)
                {
                    if (item.TryGetLocalPath() is { } localPath)
                        externalPaths.Add(localPath);
                }
            }

            return new DropContext
            {
                Data = internalData,
                ExternalFilePaths = externalPaths,
                TargetItem = FindItemUnderCursor(e.Source as Visual),
                SelectedTargetItems = [.. GetSelectedItems(control)]
            };
        }
        #endregion Drop

        #region Auxiliary methods
        private static object? FindItemUnderCursor(Visual? visual) =>
            visual.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext;

        private static IEnumerable<object> GetSelectedItems(Control control)
        {
            if (control is ListBox { SelectedItems: { } items })
                return items.Cast<object>();
            else if (control is TableView { SelectedItems: { } tableViewIitems })
                return tableViewIitems.Cast<object>();

            if (control is SelectingItemsControl { SelectedItem: { } singleItem })
                return [singleItem];

            var prop = control.GetType().GetProperty("SelectedItems");
            if (prop?.GetValue(control) is IEnumerable enumerable)
                return enumerable.Cast<object>();

            return [];
        }
        #endregion
    }
}
