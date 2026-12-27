using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums; 
using Tagger.Core.Interfaces;

namespace Tagger.Core.Implementations
{
    public class DialogService : IDialogService
    {
        string FolderPath { get; set; }
        string IDialogService.FolderPath { get => FolderPath; set => FolderPath = value; }

        private Window? GetMainWindow()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.MainWindow;
            }

            return null;
        }

        public async Task<ButtonResult> ShowMessageAsync(string title, string message, ButtonEnum btn = ButtonEnum.Ok, Icon icon = Icon.Info)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                title,
                message,
                btn,
                icon);

            var owner = GetMainWindow();
            if (owner != null)
                return await box.ShowWindowDialogAsync(owner);
            else
                return await box.ShowAsync();
        }

        public async Task ShowErrorMessageAsync(string title, string message) =>
            await ShowMessageAsync(title, message, icon: Icon.Error);

        public async Task ShowWarningMessageAsync(string title, string message) =>
            await ShowMessageAsync(title, message, icon: Icon.Warning);

        public async Task<ButtonResult> ShowQuestionMessageAsync(string title, string message) =>
            await ShowMessageAsync(title, message, ButtonEnum.YesNo, Icon.Question);

        public async Task<bool> SelectFolderAsync(string title = "Выберите папку")
        {
            var owner = GetMainWindow();
            if (owner?.StorageProvider is null)
            {
                return false;
            }

            var folders = await owner.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = title,
                AllowMultiple = false
            });

            var selectedFolder = folders.FirstOrDefault();
            if(selectedFolder != null && selectedFolder.TryGetLocalPath() != null)
            {
                FolderPath = selectedFolder.TryGetLocalPath()!;
                return true;
            }

            return false;
        }
        
    }
}
