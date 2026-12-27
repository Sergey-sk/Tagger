using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Tagger.Core.Interfaces;
using Tagger.Core.Messages;

namespace Tagger.Core.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    protected ViewModelBase()
    {
        if (this is IFolderConsumer folderConsumer)
        {
            WeakReferenceMessenger.Default.Register<FolderChangedMessage>(this, async (r, m) =>
                await folderConsumer.OnFolderChanged(m.newPath));
        }
    }
}
