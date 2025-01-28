using Application;
using Avalonia.Controls;

namespace EntryPoint.Views;

public partial class HistoryView : UserControl
{
    public HistoryView()
    {
        InitializeComponent();
    }

    private void OnRequestItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox listBox && listBox.SelectedItem is ISelect selectedItem) selectedItem.Select();
    }
}