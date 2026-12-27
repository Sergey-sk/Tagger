using CommunityToolkit.Mvvm.Messaging;
using Tagger.Core.DragDrop.DragDropContexts;
using Tagger.Core.DragDrop.DragDropHandlers.DragDropHandlerInterfaces;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;
using Tagger.Core.ViewModels.FileViewModels;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.DragDrop.DragDropHandlers
{
    public class TagDropHandler : IDropTargetHandler
    {
        private readonly IFileTagService _fileTagService;
        private readonly IFileService _fileService;
        private readonly IDialogService _dialogService;
        private readonly ITagCollectionController _tagCollectionController;

        public TagDropHandler(IFileTagService fileTagService,
                              IFileService fileService,
                              IDialogService dialogService,
                              ITagCollectionController tagCollectionController)
        {
            _fileTagService = fileTagService;
            _fileService = fileService;
            _dialogService = dialogService;
            _tagCollectionController = tagCollectionController;
        }

        public void DragOver(DropContext context)
        {
            if (context.TargetItem is not TagItemViewModel)
            {
                context.CanDrop = false;
                return;
            }

            bool hasInternalFiles = context.Data is DraggedObjectsPackage<FileItemViewModel> { Count: > 0 };
            bool hasExternalFiles = context.ExternalFilePaths.Count > 0 && context.ExternalFilePaths.All(File.Exists);

            context.CanDrop = hasInternalFiles || hasExternalFiles;
        }

        public async Task Drop(DropContext context)
        {
            if (context.TargetItem is not TagItemViewModel targetTag) return;

            var tagsToApply = context.SelectedTargetItems.OfType<TagItemViewModel>().ToList();
            if (tagsToApply.Count <= 1 || !tagsToApply.Contains(targetTag))
                tagsToApply = [targetTag];

            var tagIds = tagsToApply.Select(t => t.Id).ToList();

            if (context.Data is DraggedObjectsPackage<FileItemViewModel> draggedFiles)
            {
                var fileIds = draggedFiles.Objects.Select(f => f.Id).ToList();
                await ApplyTagToFilesAsync(tagIds, fileIds);
            }
            else if (context.ExternalFilePaths.Count > 0)
            {
                var validPaths = context.ExternalFilePaths.Where(File.Exists).ToArray();
                if (validPaths.Length > 0)
                    await HandleExternalDropAsync(tagIds, validPaths);
            }
        }

        private async Task ApplyTagToFilesAsync(List<int> tagIds, List<int> fileIds)
        {
            try
            {
                var newFileIds = await _fileTagService.LinkFilesToTagAsync([.. tagIds], [.. fileIds]);

                _tagCollectionController.AppendFilesToUiTags(tagIds, newFileIds.Count);

                WeakReferenceMessenger.Default.Send(new TagsForSelectionChangedMessage());
                WeakReferenceMessenger.Default.Send(new ApplyTagMessage(tagIds, fileIds));
            }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorMessageAsync("Ошибка", $"Ошибка: {ex.Message}");
            }
        }

        private async Task HandleExternalDropAsync(List<int> tagIds, string[] filePaths)
        {
            try
            {
                bool isOperationActive = true;

                var progress = new Progress<string>(msg =>
                {
                    if (isOperationActive)
                        WeakReferenceMessenger.Default.Send(new ChangeProgressStatus(true, msg));
                });

                var fileIds = await _fileService.AddFilesFromPathAsync(filePaths.ToList(), progress);

                var newFileIds = await _fileTagService.LinkFilesToTagAsync([.. tagIds], [.. fileIds]);

                _tagCollectionController.AppendFilesToUiTags(tagIds, newFileIds.Count);

                isOperationActive = false;

                WeakReferenceMessenger.Default.Send(new ApplyTagMessage(tagIds, fileIds));
            }
            catch (Exception ex)
            {
               await  _dialogService.ShowErrorMessageAsync("Ошибка", $"Ошибка: {ex.Message}");
            }
        }
    }
}
