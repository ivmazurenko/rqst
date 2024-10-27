using Application;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace EntryPoint.Views;

public partial class SidebarView : UserControl
{
    public SidebarView()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnRequestItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox listBox && listBox.SelectedItem is ISelect selectedItem) selectedItem.Select();
    }
}