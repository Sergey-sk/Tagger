using Tagger.Core.Model;

namespace Tagger.Core.Interfaces
{
    public interface ISavedSearchService
    {
        Task<List<SavedSearch>> LoadSavedSearchesForPathAsync(string path);
        Task AddSearchAsync(SavedSearch search);
        Task RemoveSearchAsync(SavedSearch search);
    }
}
