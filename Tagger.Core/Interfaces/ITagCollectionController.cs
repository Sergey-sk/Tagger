namespace Tagger.Core.Interfaces
{
    public interface ITagCollectionController
    {
        void AppendFilesToUiTags(List<int> tagIds, int filesCount);
    }
}
