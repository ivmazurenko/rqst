using Application;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace EntryPoint.Views;

public partial class SidebarView : UserControl
{
    public SidebarView()
    {
        InitializeComponent();
    }

    private void OnRequestItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is SelectingItemsControl listBox && listBox.SelectedItem is ISelect selectedItem)
            selectedItem.Select();
    }
}