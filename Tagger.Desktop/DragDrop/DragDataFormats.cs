using Avalonia.Input;

namespace Tagger.Desktop.DragDrop
{
    public static class DragDataFormats
    {
        public static readonly DataFormat<object> InternalPackage =
            DataFormat.CreateInProcessFormat<object>("TaggerInternalPackage");
    }
}
