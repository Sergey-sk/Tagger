using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using System.Collections.Generic;

namespace Tagger.Desktop.DragDrop
{
    public sealed class DragState
    {
        public Point? DragStartPoint { get; set; }
        public PointerPressedEventArgs? PressedArgs { get; set; }
        public object? PressedItem { get; set; }
        public List<object> SelectedItemsSnapshot { get; set; } = [];
        public ListBoxItem? PendingSelectionItem { get; set; }

        public void Reset()
        {
            DragStartPoint = null;
            PressedArgs = null;
            PressedItem = null;
            PendingSelectionItem = null;
            SelectedItemsSnapshot.Clear();
        }
    }
}
