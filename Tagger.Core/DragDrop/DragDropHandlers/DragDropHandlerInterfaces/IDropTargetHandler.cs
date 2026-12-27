using Tagger.Core.DragDrop.DragDropContexts;

namespace Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces
{
    public interface IDropTargetHandler
    {
        void DragOver(DropContext context);
        Task Drop(DropContext context);
    }
}
