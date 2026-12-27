using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MsBox.Avalonia.Enums;
using System.Collections.ObjectModel;
using Tagger.Core.Implementations;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;
using Tagger.Core.Model;

namespace Tagger.Core.ViewModels
{
    public partial class WorkspaceViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly ISavedSearchService _savedSearchService;
        private readonly AppSettingsService _appSettingsService;
        private string _searchText;

        [ObservableProperty]
        private string _currentPath;

        [ObservableProperty]
        private ObservableCollection<SavedSearch> _savedSearch;

        [ObservableProperty]
        private SavedSearch _selectedSavedSearch;

        [ObservableProperty]
        private string _selectedQuickAccessPath;

        [ObservableProperty]
        private ObservableCollection<string> _quickAccess = new();

        private bool _isUpdatingPath = false;

        public WorkspaceViewModel(IDialogService dialogService,
                                  ISavedSearchService savedSearchService,
                                  AppSettingsService appSettingsService)
        {
            _dialogService = dialogService;
            _savedSearchService = savedSearchService;
            _appSettingsService = appSettingsService;

            LoadQuickAccess();

            var folderPath = _appSettingsService.GetSetting("FolderPath");
            CurrentPath = Directory.Exists(folderPath)
                ? folderPath
                : "Не указана";

            WeakReferenceMessenger.Default.Register<SearchToSaveMessage>(this, (r, message) =>
            {
                _searchText = message.search;
            });
        }

        private void LoadQuickAccess()
        {
            string rawFolders = _appSettingsService.GetSetting("RecentFoldersRaw");

            if (!string.IsNullOrEmpty(rawFolders))
            {
                var folders = rawFolders.Split(';', StringSplitOptions.RemoveEmptyEntries);
                QuickAccess = new ObservableCollection<string>();

                foreach (var folder in folders)
                {
                    if (Directory.Exists(folder))
                        QuickAccess.Add(folder);
                }

            }
            else
            {
                QuickAccess = new ObservableCollection<string>
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                };
            }
        }

        partial void OnCurrentPathChanged(string value)
        {
            if (string.IsNullOrEmpty(value) || value == "Не выбрана" || value == "Не указана") return;

            LoadSearchForPathCommand.ExecuteAsync(value);

            _appSettingsService.SetSetting("FolderPath", value);
            _appSettingsService.SaveSettings();

            WeakReferenceMessenger.Default.Send(new FolderChangedMessage(value));

            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                _isUpdatingPath = true;
                try
                {
                    if (!QuickAccess.Contains(value))
                    {
                        QuickAccess.Insert(0, value);

                        if (QuickAccess.Count > 5)
                            QuickAccess.RemoveAt(QuickAccess.Count - 1);
                    }
                    else
                    {
                        QuickAccess.Move(QuickAccess.IndexOf(value), 0);
                    }

                    SelectedQuickAccessPath = value;


                    _appSettingsService.SetSetting("RecentFoldersRaw", string.Join(";", QuickAccess));
                    _appSettingsService.SaveSettings();
                }
                finally
                {
                    _isUpdatingPath = false;
                }
            });
        }

        partial void OnSelectedSavedSearchChanged(SavedSearch value)
        {
            WeakReferenceMessenger.Default.Send(new ApplySavedSearchMessage(value));
        }

        partial void OnSelectedQuickAccessPathChanged(string value)
        {
            if (_isUpdatingPath) return;

            if (CurrentPath != value && !string.IsNullOrEmpty(value) && Directory.Exists(value))
                CurrentPath = value;
        }

        [RelayCommand]
        private async Task LoadSearchForPathAsync(string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            var filteredSearches = await _savedSearchService.LoadSavedSearchesForPathAsync(path);

            if (SavedSearch == null)
                SavedSearch = new ObservableCollection<SavedSearch>(filteredSearches);
            else
            {
                SavedSearch.Clear();
                foreach (var search in filteredSearches)
                    SavedSearch.Add(search);
            }
        }

        [RelayCommand]
        private async Task ChooseFolder()
        {
            if (await _dialogService.SelectFolderAsync())
            {
                CurrentPath = _dialogService.FolderPath;
            }
        }

        [RelayCommand]
        private async Task SaveCurrentSearch()
        {
            if (string.IsNullOrEmpty(_searchText))
            {
                await _dialogService.ShowErrorMessageAsync("Ошибка", "Введите поиск для сохранения");
                return;
            }

            if (SavedSearch.Any(s => s.QueryText == _searchText))
            {
                await _dialogService.ShowWarningMessageAsync("Внимание!", "Поиск уже сохранен");
            }

            var newSearch = new SavedSearch { QueryText = _searchText, FolderPath = CurrentPath };

            await _savedSearchService.AddSearchAsync(newSearch);

            SavedSearch.Add(newSearch);
            _selectedSavedSearch = newSearch;
            OnPropertyChanged(nameof(SelectedSavedSearch));
        }

        [RelayCommand]
        private async Task RemoveSavedSearch(SavedSearch search)
        {
            var result = await _dialogService.ShowQuestionMessageAsync("Подтверждение удаления", "Удалить сохраненный поиск?");

            if (result == ButtonResult.Yes && search != null)
            {
                await _savedSearchService.RemoveSearchAsync(search);
                SavedSearch.Remove(search);
            }
        }
    }
}
