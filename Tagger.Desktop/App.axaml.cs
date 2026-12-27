using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tagger.Core.Db;
using Tagger.Core.DragDrop.DragDropHandlers;
using Tagger.Core.Implementations;
using Tagger.Core.Interfaces;
using Tagger.Core.ViewModels;
using Tagger.Core.ViewModels.FileViewModels;
using Tagger.Core.ViewModels.TagManager;
using Tagger.Desktop.Views;

namespace Tagger.Desktop;

public partial class App : Application
{
    private IHost? _host;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
        {
            var connectionString = DatabaseConfig.GetConnectionString();
            options.UseSqlite(connectionString);
        });

        builder.Services.AddSingleton<AppSettingsService>();

        builder.Services.AddTransient<MainViewModel>();

        builder.Services.AddTransient<FileViewerViewModel>();
        builder.Services.AddTransient<InfoPanelViewModel>();
        builder.Services.AddTransient<ScannerViewModel>();
        builder.Services.AddTransient<TagManagerViewModel>();
        builder.Services.AddTransient<WorkspaceViewModel>();

        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<FolderWorkspaceViewModel>();

        builder.Services.AddSingleton<FileGridViewModel>();
        builder.Services.AddSingleton<TagListViewModel>();

        builder.Services.AddTransient<TagSelectionFilterViewModel>();
        builder.Services.AddTransient<TagCrudActionsViewModel>();

        builder.Services.AddTransient<InfoBarViewModel>();

        builder.Services.AddSingleton<IDialogService, DialogService>();
        builder.Services.AddSingleton<ITagService, TagService>();
        builder.Services.AddSingleton<IScanningService, ScanningService>();
        builder.Services.AddSingleton<ISavedSearchService, SavedSearchService>();
        builder.Services.AddSingleton<IFileService, FileService>();
        builder.Services.AddSingleton<IFileTagService, FileTagService>();
        builder.Services.AddSingleton<IInfoPanelService, InfoPanelService>();
        builder.Services.AddSingleton<ITagCacheService, TagCacheService>();
        builder.Services.AddSingleton<ITagStateContext, TagStateContext>();

        builder.Services.AddSingleton<IFileCollectionController>(sp => sp.GetRequiredService<FileGridViewModel>());
        builder.Services.AddSingleton<ITagCollectionController>(sp => sp.GetRequiredService<TagListViewModel>());

        builder.Services.AddTransient<TagDragHandler>();
        builder.Services.AddTransient<TagDropHandler>();
        builder.Services.AddTransient<FileDragHandler>();
        builder.Services.AddTransient<FileDropHandler>();

        builder.Services.AddHostedService<BackgroundScaningService>();

        builder.Services.AddSingleton<MainWindow>();

        _host = builder.Build();

        await _host.StartAsync();

        var contextFactory = _host.Services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        var mainViewModel = _host.Services.GetRequiredService<MainViewModel>();

        using (var context = contextFactory.CreateDbContext())
        {
            //context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel,
            };

            desktop.ShutdownRequested += async (_, _) =>
            {
                if (_host is not null)
                {
                    await _host.StopAsync();
                    _host.Dispose();
                }
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}