using Tagger.Core.DragDrop.DragDropContexts;

namespace Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces
{
    public interface IDragSourceHandler
    {
        void StartDrag(DragStartContext context);
    }
}
