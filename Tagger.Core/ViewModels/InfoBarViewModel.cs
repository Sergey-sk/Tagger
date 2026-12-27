using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Text;
using System.Timers;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;

namespace Tagger.Core.ViewModels
{
    public partial class InfoBarViewModel : ViewModelBase
    {
        private readonly IScanningService _scanningService;
        private readonly System.Timers.Timer _closeTimer;
        private TimeSpan _remainingTime;
        private DateTime _lastStartTime;
        private readonly TimeSpan _defaultDuration = TimeSpan.FromSeconds(10);

        [ObservableProperty]
        private bool _isInfoBarOpen;

        [ObservableProperty]
        private string _title;

        private int _newFilesCount;
        private int _deletedFilesCount;
        private CancellationTokenSource? _closeCts;
        private readonly string _rootPath = Environment.GetEnvironmentVariable("SystemDrive") + "\\";


        public InfoBarViewModel(IScanningService scanningService)
        {
            _scanningService = scanningService;

            _closeTimer = new System.Timers.Timer
            {
                AutoReset = false
            };
            _closeTimer.Elapsed += OnTimerElapsed;

            WeakReferenceMessenger.Default.Register<BackgroundScanFoundChangesMessage>(this, (r, m) =>
            {
                IsInfoBarOpen = true;
                _newFilesCount = m.newFilesCount;
                _deletedFilesCount = m.deletedFilesCount;

                var sb = new StringBuilder();

                if (_newFilesCount > 0) sb.Append($"Найдено {_newFilesCount} новых файлов.");
                if (_deletedFilesCount > 0) sb.Append($" {_deletedFilesCount} файлов удаленно.");

                Title = sb.ToString();
            });
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e) =>
            CloseInfoBar();

        partial void OnIsInfoBarOpenChanged(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                StartTimer(_defaultDuration);
            }
            else
            {
                _closeTimer.Stop();
            }
        }

        private void StartTimer(TimeSpan duration)
        {
            _closeTimer.Stop();
            if(duration <= TimeSpan.Zero)
            {
                IsInfoBarOpen = false;
                return;
            }

            _remainingTime = duration;
            _lastStartTime = DateTime.UtcNow;
            _closeTimer.Interval = duration.TotalMilliseconds;
            _closeTimer.Start();
        }

        [RelayCommand]
        private void PauseAutoClose()
        {
            if (!_closeTimer.Enabled) return;

            _closeTimer.Stop();
            var elapsed = DateTime.UtcNow - _lastStartTime;
            _remainingTime -= elapsed;
        }

        [RelayCommand]
        private void ResumeAutoClose()
        {
            if(!IsInfoBarOpen || _closeTimer.Enabled) return;

            StartTimer(_remainingTime);
        }

        [RelayCommand]
        public void CloseInfoBar()
        {
            WeakReferenceMessenger.Default.Send(new DiscardChangesFiles());
            IsInfoBarOpen = false;
        }

        [RelayCommand]
        public void UpdateFileChanges()
        {
            WeakReferenceMessenger.Default.Send(new ApplyChangesFiles());
            IsInfoBarOpen = false;
        }

        [RelayCommand]
        public void DiscardFileChanges()
        {
            WeakReferenceMessenger.Default.Send(new DiscardChangesFiles());
            IsInfoBarOpen = false;
        }
    }
}
