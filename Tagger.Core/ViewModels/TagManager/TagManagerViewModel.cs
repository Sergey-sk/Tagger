using CommunityToolkit.Mvvm.ComponentModel;
using Tagger.Core.DragDrop.DragDropHandlers;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;
using Tagger.Core.Interfaces;

namespace Tagger.Core.ViewModels.TagManager
{
    public partial class TagManagerViewModel : ObservableObject
    {
        public IDragSourceHandler TagDragHandler { get; }
        public IDropTargetHandler TagDropHandler { get; }

        public TagListViewModel TagList { get; }
        public TagSelectionFilterViewModel TagSelectionFilter { get; }
        public TagCrudActionsViewModel TagCrudActions { get; }

        public TagManagerViewModel(TagListViewModel tagList,
                                   TagSelectionFilterViewModel tagSelectionFilter,
                                   TagCrudActionsViewModel tagCrudActions,
                                   IDialogService dialogService,
                                   ITagService tagService,
                                   ITagStateContext tagStateContext,
                                   IFileTagService fileTagService,
                                   IFileService fileService,
                                   TagDragHandler tagDragHandler,
                                   TagDropHandler tagDropHandler)
        {
            TagList = tagList;
            TagSelectionFilter = tagSelectionFilter;
            TagCrudActions = tagCrudActions;

            TagDragHandler = tagDragHandler;
            TagDropHandler = tagDropHandler;
        }
    }
}
