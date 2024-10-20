using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace kitten.Views;

public partial class RequestListItemView : UserControl
{
    public RequestListItemView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}