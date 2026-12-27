using MsBox.Avalonia.Enums;

namespace Tagger.Core.Interfaces
{
    public interface IDialogService
    {
        string FolderPath { get; set; }
        Task<ButtonResult> ShowMessageAsync(string title, string message, ButtonEnum btn = ButtonEnum.Ok, Icon icon = Icon.Info);
        Task ShowErrorMessageAsync(string title, string message);
        Task ShowWarningMessageAsync(string title, string message);
        Task<ButtonResult> ShowQuestionMessageAsync(string title, string message);
        Task<bool> SelectFolderAsync(string title = "Выберите папку");
    }
}
