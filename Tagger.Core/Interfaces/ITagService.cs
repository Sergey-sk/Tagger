using Tagger.Core.Model;

namespace Tagger.Core.Interfaces
{
    public interface ITagService
    {
        Task<List<Tag>> LoadTagsAsync();
        Task<Tag> CreateTagAsync(string tagName);
        Task RemoveTagsAsync(HashSet<int> tagId);
        Task<List<int>> GetFileIdsByPathAsync(List<string> paths);
        Task<List<FileRecord>> GetFilesByIdsAsync(List<int> fileIds);
        Task<int> GetFilesCountByTagIds(HashSet<int> tagId);
    }
}
