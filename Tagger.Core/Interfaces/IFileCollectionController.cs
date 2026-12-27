using Tagger.Core.Model;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.Interfaces
{
    public interface IFileCollectionController
    {
        void AppendTagsToUiFiles(List<int> fileIds, List<TagItemViewModel> uiTags, List<Tag> dbTags);
    }
}
