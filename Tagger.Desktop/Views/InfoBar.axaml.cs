using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Tagger.Core.ViewModels;

namespace Tagger.Desktop.Views
{
    public partial class InfoBar : UserControl
    {
        public InfoBar()
        {
            InitializeComponent();
        }

        private void OnPointerEntered(object? sender, PointerEventArgs e)
        {
            if(DataContext is MainViewModel vm)
            {
                vm.InfoBar.PauseAutoCloseCommand.Execute(null);
            }
        }

        private void OnPointerExited(object? sender, PointerEventArgs e)
        {
            if(DataContext is MainViewModel vm)
            {
                vm.InfoBar.ResumeAutoCloseCommand.Execute(null);
            }
        }
    }
}