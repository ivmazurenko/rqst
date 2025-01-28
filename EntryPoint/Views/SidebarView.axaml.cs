using Application;
using Avalonia.Controls;

namespace EntryPoint.Views;

public partial class SidebarView : UserControl
{
    public SidebarView()
    {
        InitializeComponent();
    }

    private void OnRequestItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox listBox && listBox.SelectedItem is ISelect selectedItem) selectedItem.Select();
    }
}