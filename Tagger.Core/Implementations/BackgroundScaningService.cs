using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Hosting;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;

namespace Tagger.Core.Implementations
{
    public class BackgroundScaningService : BackgroundService
    {
        private readonly IDialogService _dialogService;
        private readonly AppSettingsService _appSettingsService;
        private readonly PeriodicTimer _scaningTimer;

        public BackgroundScaningService(IDialogService dialogService, AppSettingsService appSettingsService)
        {
            _dialogService = dialogService;
            _appSettingsService = appSettingsService;

            int initialMinutes = int.TryParse(_appSettingsService.GetSetting("BackgroundScanTime"), out int time)
                ? time : 30;

            _scaningTimer = new(TimeSpan.FromMinutes(initialMinutes));

            WeakReferenceMessenger.Default.Register<ChangeBackgroundScanTimeMessage>(this, (r, m) =>
            {
                _scaningTimer.Period = TimeSpan.FromMinutes(m.Minutes);
            });
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (await _scaningTimer.WaitForNextTickAsync(stoppingToken))
                {
                    WeakReferenceMessenger.Default.Send(new StartBackroundScan());
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorMessageAsync("Ошибка!", $"Ошибка фонового таймера: {ex.Message}");
            }
        }
    }
}
