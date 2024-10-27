using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EntryPoint.Views;

public partial class RequestDetailsView : UserControl
{
    public RequestDetailsView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}