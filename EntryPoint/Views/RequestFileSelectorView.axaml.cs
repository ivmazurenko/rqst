using Application;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace EntryPoint.Views;

public partial class RequestFileSelectorView : UserControl
{
    public RequestFileSelectorView()
    {
        InitializeComponent();
    }

    private void OnRequestItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is SelectingItemsControl { SelectedItem: ISelect selectedItem })
            selectedItem.Select();
    }
}