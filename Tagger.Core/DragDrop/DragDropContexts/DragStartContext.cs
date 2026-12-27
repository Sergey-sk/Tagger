namespace Tagger.Core.DragDrop.DragDropContexts
{
    public class DragStartContext
    {
        public object? SourceItem { get; init; }
        public IReadOnlyList<object> SelectedItems { get; init; } = [];
        public object? Data { get; set; }
        public bool CanStart { get; set; }
    }
}
