using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Tagger.Core.Implementations;
using Tagger.Core.Messages;
using Tagger.Core.ViewModels.FileViewModels;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly AppSettingsService _appSettingsService;
    public WorkspaceViewModel Workspace { get; }
    public ScannerViewModel Scanner { get; }
    public FileViewerViewModel FileViewer { get; }
    public TagManagerViewModel TagManager { get; }
    public InfoPanelViewModel InfoPanel { get; }
    public InfoBarViewModel InfoBar { get; }


    [ObservableProperty]
    private string _currentTheme = "Default";

    [ObservableProperty]
    private bool _isLightTheme = false;

    [ObservableProperty]
    private bool _isDarkTheme = false;

    [ObservableProperty]
    private bool _isDefaultTheme = true;

    [ObservableProperty]
    private bool _is15Minutes = false;

    [ObservableProperty]
    private bool _is30Minutes = false;

    [ObservableProperty]
    private bool _is60Minutes = false;

    public MainViewModel(FileViewerViewModel fileViewer,
                         WorkspaceViewModel workspace,
                         ScannerViewModel scanner,
                         TagManagerViewModel tagManager,
                         InfoPanelViewModel infoPanel,
                         InfoBarViewModel infoBar,
                         AppSettingsService appSettingsService)
    {
        _appSettingsService = appSettingsService;

        FileViewer = fileViewer;
        Workspace = workspace;
        Scanner = scanner;
        Scanner = scanner;
        TagManager = tagManager;
        InfoPanel = infoPanel;
        InfoBar = infoBar;

        CurrentTheme = _appSettingsService.GetSetting("Theme", "Default");
        CheckTime();
    }

    partial void OnCurrentThemeChanging(string value)
    {
        if (value == "Dark")
        {
            Application.Current?.RequestedThemeVariant = ThemeVariant.Dark;
            IsDarkTheme = true;
            IsLightTheme = false;
            IsDefaultTheme = false;
        }
        else if (value == "Light")
        {
            Application.Current?.RequestedThemeVariant = ThemeVariant.Light;
            IsDarkTheme = false;
            IsLightTheme = true;
            IsDefaultTheme = false;
        }
        else
        {
            Application.Current?.RequestedThemeVariant = ThemeVariant.Default;
            IsDarkTheme = false;
            IsLightTheme = false;
            IsDefaultTheme = true;
        }
    }

    [RelayCommand]
    private void ChangeTheme(string theme)
    {
        CurrentTheme = theme;
        _appSettingsService.SetSetting("Theme", theme);
        _appSettingsService.SaveSettings();
    }

    [RelayCommand]
    private void ChangeBackgroundScanTime(string time)
    {
        _appSettingsService.SetSetting("BackgroundScanTime", time);
        _appSettingsService.SaveSettings();

        if (int.TryParse(time, out int minutes))
        {
            WeakReferenceMessenger.Default.Send(new ChangeBackgroundScanTimeMessage(minutes));
            switch (minutes)
            {
                case 15:
                    Is15Minutes = true;
                    break;
                case 30:
                    Is30Minutes = true;
                    break;
                case 60:
                    Is60Minutes = true;
                    break;
                default:
                    break;
            }
        }
    }

    private void CheckTime()
    {
        if (int.TryParse(_appSettingsService.GetSetting("BackgroundScanTime"), out int minutes))
        {
            switch (minutes)
            {
                case 15:
                    Is15Minutes = true;
                    Is30Minutes = false;
                    Is60Minutes = false;
                    break;
                case 30:
                    Is30Minutes = true;
                    Is15Minutes = false;
                    Is60Minutes = false;
                    break;
                case 60:
                    Is60Minutes = true;
                    Is15Minutes = false;
                    Is30Minutes = false;
                    break;
                default:
                    break;
            }
        }
    }
}
