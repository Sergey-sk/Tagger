namespace Tagger.Core.DragDrop.DragDropContexts
{
    public class DropContext
    {
        public object? Data { get; init; }
        public IReadOnlyList<string> ExternalFilePaths { get; init; } = [];
        public object? TargetItem { get; init; }
        public IReadOnlyList<object> SelectedTargetItems { get; init; } = [];
        public bool CanDrop { get; set; }
    }
}
