using CommunityToolkit.Mvvm.Messaging;
using Tagger.Core.DragDrop.DragDropContexts;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;
using Tagger.Core.ViewModels.FileViewModels;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.DragDrop.DragDropHandlers
{
    public class FileDropHandler : IDropTargetHandler
    {
        private readonly IFileTagService _fileTagService;
        private readonly IFileService _fileService;
        private readonly IDialogService _dialogService;
        private readonly IFileCollectionController _fileCollectionController;

        public FileDropHandler(IFileTagService fileTagService,
                               IFileService fileService,
                               IDialogService dialogService,
                               IFileCollectionController fileCollectionController)
        {
            _fileTagService = fileTagService;
            _fileService = fileService;
            _dialogService = dialogService;
            _fileCollectionController = fileCollectionController;
        }

        public void DragOver(DropContext context)
        {
            if(context.TargetItem is not FileItemViewModel)
            {
                context.CanDrop = false;
                return;
            }

            context.CanDrop = context.Data is DraggedObjectsPackage<TagItemViewModel> { Count: > 0 };
        }

        public async Task Drop(DropContext context)
        {
            if (context.TargetItem is not FileItemViewModel targetFile) return;

            var filesToApply = context.SelectedTargetItems.OfType<FileItemViewModel>().ToList();
            if (filesToApply.Count <= 1 || !filesToApply.Contains(targetFile))
                filesToApply = [targetFile];

            var fileIds = filesToApply.Select(t => t.Id).ToList();

            if (context.Data is DraggedObjectsPackage<TagItemViewModel> draggedTags)
            {
                await ApplyTagsToFilesAsync(fileIds, draggedTags);
            }
        }

        /// <summary>
        /// Вызывается при перетаскивании тега на файл
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="tagIds"></param>
        /// <returns></returns>
        private async Task ApplyTagsToFilesAsync(List<int> fileIds, DraggedObjectsPackage<TagItemViewModel> uiTags)
        {
            try
            {
                var tagIds = uiTags.Objects.Select(t => t.Id).ToList();
                var (addedTagIds, addedFileIds) = await _fileTagService.LinkTagsToFileAsync([.. fileIds], [.. tagIds]);
                var tags = await _fileService.GetTagsByIds(tagIds);

                _fileCollectionController.AppendTagsToUiFiles(fileIds, uiTags.Objects, tags);

                WeakReferenceMessenger.Default.Send(new TagsForSelectionChangedMessage());
                WeakReferenceMessenger.Default.Send(new ApplyFileMessage(addedTagIds, addedFileIds));
            }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorMessageAsync("Ошибка", $"Ошибка: {ex.Message}");
            }
        }
    }
}
