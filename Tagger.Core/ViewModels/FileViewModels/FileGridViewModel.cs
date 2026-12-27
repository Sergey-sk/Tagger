using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MsBox.Avalonia.Enums;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;
using Tagger.Core.Model;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.ViewModels.FileViewModels
{
    public partial class FileGridViewModel : ViewModelBase, IFileCollectionController
    {
        private readonly IFileService _fileService;
        private readonly ITagCacheService _tagCacheService;
        private readonly IDialogService _dialogService;

        private Dictionary<int, TagItemViewModel> _globalUiTags = [];

        [ObservableProperty]
        private ObservableCollection<FileItemViewModel> _files = [];

        public ObservableCollection<FileItemViewModel> SelectedFiles { get; set; } = [];
        public long SelectedFilesSize => SelectedFiles.Sum(f => f.Size);
        private CancellationTokenSource? _selectionDebounceCts;
        private int _lastNotifiedSelectionCount = 0;

        public FileGridViewModel(IFileService fileService,
                                 ITagCacheService tagCacheService,
                                 IDialogService dialogService)
        {
            _fileService = fileService;
            _tagCacheService = tagCacheService;
            _dialogService = dialogService;

            SelectedFiles.CollectionChanged += OnSelectedFilesCollectionChanged;

            RegisterMessages();
        }

        private void RegisterMessages()
        {
            WeakReferenceMessenger.Default.Register<SearchResultAvailableMessage>(this, (r, m) =>
            {
                Files.Clear();
                foreach (var file in m.foundFiles)
                    Files.Add(file);
            });

            WeakReferenceMessenger.Default.Register<ApplyTagMessage>(this, async (r, message) =>
                await OnApplyTag(message));

            WeakReferenceMessenger.Default.Register<RemoveTagMessage>(this, async (r, message) =>
                await OnRemoveTag(message));

            WeakReferenceMessenger.Default.Register<DetachTagMessage>(this, async (r, message) =>
                await DetachTagFromUIFiles(message.tagId, message.detachedFiles));
        }

        private async void OnSelectedFilesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(SelectedFilesSize));

            _selectionDebounceCts?.Cancel();
            _selectionDebounceCts?.Dispose();
            _selectionDebounceCts = new CancellationTokenSource();
            var token = _selectionDebounceCts.Token;

            try
            {
                await Task.Delay(10, token);

                var currentSelection = SelectedFiles.ToList();
                int previousCount = _lastNotifiedSelectionCount;
                _lastNotifiedSelectionCount = currentSelection.Count;

                WeakReferenceMessenger.Default.Send(new SelectedItemsChangedMessage(currentSelection, previousCount));
            }
            catch (TaskCanceledException)
            {
            }
        }

        /// <summary>
        /// Вызывается при перетаскивании файла на тег или применении файла к тегу
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private async Task OnApplyTag(ApplyTagMessage message)
        {
            _globalUiTags = await _tagCacheService.GetOrCreateCacheAsync();

            if (!_globalUiTags.ContainsKey(message.tagIds.FirstOrDefault()))
            {
                _globalUiTags = await _tagCacheService.UpdateAsync();
            }

            var savedTags = await _fileService.GetTagsByIds(message.tagIds);
            if (savedTags == null || savedTags.Count == 0) return;

            foreach (var tag in savedTags)
            {
                if (!_globalUiTags.TryGetValue(tag.Id, out var uiTag)) return;

                var fileIdsSet = message.fileIds.ToHashSet();

                var uiFilesToUpdate = Files
                    .Where(f => fileIdsSet.Contains(f.Id))
                    .ToList();

                foreach (var uiFile in uiFilesToUpdate)
                {
                    if (!uiFile.Tags.Any(t => t.Id == tag.Id))
                        uiFile.Tags.Add(uiTag);
                }
            }

            //WeakReferenceMessenger.Default.Send(new ApplyTagToSearch([]));
        }

        private async Task OnRemoveTag(RemoveTagMessage message)
        {
            var selectedTags = await _tagCacheService.GetSelectedTags();
            selectedTags.RemoveAll(t => message.tagIds.Contains(t.Id));

            WeakReferenceMessenger.Default.Send(new ApplyTagToSearch([]));
        }

        private async Task DetachTagFromUIFiles(int tagId, HashSet<int> fileIdsSet)
        {
            _globalUiTags = await _tagCacheService.GetOrCreateCacheAsync();

            if (!_globalUiTags.TryGetValue(tagId, out var uiTag)) return;

            var uiFilesToUpdate = Files
                .Where(f => fileIdsSet.Contains(f.Id))
                .ToList();

            foreach (var uiFile in uiFilesToUpdate)
            {
                uiFile.Tags.Remove(uiTag);
            }
        }

        public void AppendTagsToUiFiles(List<int> fileIds, List<TagItemViewModel> uiTags, List<Tag> dbTags)
        {
            var uiFiles = Files.Where(f => fileIds.Contains(f.Id)).ToList();
            foreach (var uiFile in uiFiles)
            {
                foreach (var uiTag in uiTags)
                {
                    if (!uiFile.Tags.Any(t => t.Id == uiTag.Id))
                    {
                        uiFile.Tags.Add(uiTag);
                        _tagCacheService.AddTagForSelection(uiTag);
                    }
                }
            }
        }

        [RelayCommand]
        public async Task DetachTagsFromFile(FileItemViewModel file)
        {
            var result = await _dialogService.ShowQuestionMessageAsync("Открепление тегов", "Открепить все теги от этого файла?");

            if (result == ButtonResult.No) return;

            await _fileService.DetachAllTagsFromFilesAsync(file.Id);

            WeakReferenceMessenger.Default.Send(new DetachAllTagMessage(file));

            var uiFile = Files.FirstOrDefault(f => f.Id == file.Id);
            if (uiFile != null)
                uiFile.Tags.Clear();
        }
    }
}
