using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using System;
using Tagger.Core.ViewModels.TagManager;

namespace Tagger.Desktop.Views
{
    public partial class LeftSideBarView : UserControl
    {
        public static readonly DataFormat<TagItemViewModel> MyTagFormat =
            DataFormat.CreateInProcessFormat<TagItemViewModel>("MyTag");

        public LeftSideBarView()
        {
            InitializeComponent();

            tagList.AddHandler(PointerPressedEvent, (sender, e) =>
            {
                if (e.Properties.IsRightButtonPressed)
                    e.Handled = true;

            }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        }
    }
}