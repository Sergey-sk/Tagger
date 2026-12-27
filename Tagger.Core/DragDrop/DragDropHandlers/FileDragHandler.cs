using Tagger.Core.DragDrop.DragDropContexts;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;
using Tagger.Core.Interfaces;
using Tagger.Core.ViewModels.FileViewModels;

namespace Tagger.Core.DragDrop.DragDropHandlers
{
    public class FileDragHandler : IDragSourceHandler
    {
        private readonly IDialogService _dialogService;

        public FileDragHandler(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        public void StartDrag(DragStartContext context)
        {
            if (context.SourceItem is not FileItemViewModel draggedFile) return;

            var selectedFiles = context.SelectedItems.OfType<FileItemViewModel>().ToList();
            if(!selectedFiles.Contains(draggedFile))
                selectedFiles = [draggedFile];

            context.Data = new DraggedObjectsPackage<FileItemViewModel>
            {
                Count = selectedFiles.Count,
                Objects = selectedFiles
            };
            context.CanStart = true;
        }
    }
}
