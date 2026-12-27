using Tagger.Core.Model;

namespace Tagger.Core.Interfaces
{
    public interface IFileService
    {
        Task<List<FileRecord>> LoadFirstBatchFilesAsync(string path, CancellationToken token);
        Task<List<FileRecord>> LoadFilesForPathInBackgroundAsync(string path, CancellationToken token);
        Task<List<FileRecord>> SearchWithDebounceAsync(
            string searchText,
            string path,
            HashSet<int> tagIds,
            CancellationToken token);
        Task<List<Tag>> GetTagsByIds(List<int> tagIds);

        Task DetachTagFromFilesAsync(int tagId, List<int> selectedFileIds);

        Task DetachAllTagsFromFilesAsync(int fileId);

        Task<List<int>> AddFilesFromPathAsync(List<string> paths, IProgress<string> progress);
    }
}
