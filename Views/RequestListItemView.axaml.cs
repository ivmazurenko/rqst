using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace kitten.Views;

public partial class HttpFileView : UserControl
{
    public HttpFileView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}