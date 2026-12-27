using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using System.Linq;
using Tagger.Core.ViewModels;
using Tagger.Core.ViewModels.FileViewModels;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Desktop.Views
{
    public partial class MainWorkspaceView : UserControl
    {
        public MainWorkspaceView()
        {
            InitializeComponent();

            filesTableView.Loaded += (_, _) =>
            {
                var headerRow = filesTableView.GetVisualDescendants()
                .OfType<Border>()
                .FirstOrDefault(b => b.Name == "PART_HeaderRow");

                if (headerRow != null)
                {
                    headerRow.Background = Brushes.Transparent;
                    headerRow.BorderThickness = new Avalonia.Thickness(0);
                }
            };
        }

        private void FilesTableView_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            if (e.Source is Visual visual &&
                visual.FindAncestorOfType<TableViewRow>()?.DataContext is FileItemViewModel fileItem)
            {
                if (fileItem.OpenFileCommand.CanExecute(null))
                {
                    fileItem.OpenFileCommand.Execute(null);
                }
            }
        }
    }
}