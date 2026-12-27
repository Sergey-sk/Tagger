using System.Collections.ObjectModel;
using System.ComponentModel;
using Tagger.Core.Model;
using Tagger.Core.ViewModels.FileViewModels;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Core.Interfaces
{
    public interface ITagStateContext : INotifyPropertyChanged
    {
        ObservableCollection<TagItemViewModel> Tags { get; set; }
        ObservableCollection<TagItemViewModel> SelectedTags { get; set; }
        List<FileItemViewModel> SelectedFiles { get; set; }
        string SearchText { get; set; }

        void AddTag(TagItemViewModel tag);
        void AddTag(Tag tag);
        void RemoveTags(HashSet<int> tagIds);
        void UpdateFileCountForTag(int tagId, int delta);
        void RemoveSelectedTags(List<TagItemViewModel> tags);
    }
}
