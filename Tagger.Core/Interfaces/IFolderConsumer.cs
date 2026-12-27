namespace Tagger.Core.Interfaces
{
    public interface IFolderConsumer
    {
        ValueTask OnFolderChanged(string path);
    }
}
