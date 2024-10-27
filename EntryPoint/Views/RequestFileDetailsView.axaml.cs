using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EntryPoint.Views;

public partial class RequestFileDetailsView : UserControl
{
    public RequestFileDetailsView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}