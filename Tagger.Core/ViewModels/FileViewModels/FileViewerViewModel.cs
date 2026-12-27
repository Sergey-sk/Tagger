using CommunityToolkit.Mvvm.ComponentModel;
using Tagger.Core.DragDrop.DragDropHandlers;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;
using Tagger.Core.Interfaces;

namespace Tagger.Core.ViewModels.FileViewModels
{
    public partial class FileViewerViewModel : ViewModelBase
    {
        public SearchViewModel SearchBox { get; }
        public FileGridViewModel Grid { get; }
        public FolderWorkspaceViewModel Workspace { get; }

        public IDragSourceHandler FileDragHandler { get; }
        public IDropTargetHandler FileDropHandler { get; }

        [ObservableProperty]
        private bool _isPanelOpen = false;


        public FileViewerViewModel(SearchViewModel searchBox,
                                   FileGridViewModel grid,
                                   FolderWorkspaceViewModel workspace,
                                   IDialogService dialogService,
                                   IFileService fileService,
                                   IFileTagService fileTagService,
                                   FileDragHandler fileDragHandler,
                                   FileDropHandler fileDropHandler)
        {
            SearchBox = searchBox;
            Grid = grid;
            Workspace = workspace;

            FileDragHandler = fileDragHandler;
            FileDropHandler = fileDropHandler;
        }
    }
}