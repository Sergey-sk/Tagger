using Tagger.Core.DragDrop.DragDropContexts;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;
using Tagger.Core.Interfaces;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.DragDrop.DragDropHandlers
{
    public class TagDragHandler : IDragSourceHandler
    {
        private readonly IDialogService _dialogService;
        private readonly ITagStateContext _tagStateContext;

        public TagDragHandler(IDialogService dialogService, ITagStateContext tagStateContext)
        {
            _dialogService = dialogService;
            _tagStateContext = tagStateContext;
        }

        public void StartDrag(DragStartContext context)
        {
            if (context.SourceItem is not TagItemViewModel draggerTag) return;

            var selectedTags = context.SelectedItems.OfType<TagItemViewModel>().ToList();
            if(!selectedTags.Contains(draggerTag))
                selectedTags = [draggerTag];

            context.Data = new DraggedObjectsPackage<TagItemViewModel>
            {
                Count = selectedTags.Count,
                Objects = selectedTags
            };
            context.CanStart = true;

            _tagStateContext.RemoveSelectedTags(selectedTags);
        }
    }
}
