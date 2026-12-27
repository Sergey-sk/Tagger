using Tagger.Core.Dto;

namespace Tagger.Core.Interfaces
{
    public interface IScanningService
    {
        Task<ScanResult> ScanDirectoryAsync(string path,
            string lastSuccessScanTime,
            IProgress<int>? progress,
            CancellationToken cancellationToken,
            bool isBackground = false);

        Task ApplyBackgroundScanChangesAsync(string rootPath, CancellationToken cancellationToken);

        Task DiscardBackgroundScanChangesAsync(string rootPath, CancellationToken cancellationToken);
    }
}
