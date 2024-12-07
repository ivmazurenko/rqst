using Application;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EntryPoint.Views;

public partial class HeadersView : UserControl
{
    public HeadersView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}