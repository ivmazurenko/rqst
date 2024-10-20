using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace kitten.Views;

public partial class SidebarView : UserControl
{
    public SidebarView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}