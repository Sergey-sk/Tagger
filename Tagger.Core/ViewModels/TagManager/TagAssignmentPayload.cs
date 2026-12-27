using Tagger.Core.ViewModels.FileViewModels;

namespace Tagger.Core.ViewModels.TagManager
{
    public class TagAssignmentPayload
    {
        public List<int> TagIds { get; set; }
        public List<FileItemViewModel> Files { get; set; }

        public TagAssignmentPayload(List<int> tagIds, List<FileItemViewModel> files)
        {
            TagIds = tagIds;
            Files = files;
        }
    }
}
