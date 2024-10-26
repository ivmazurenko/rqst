namespace kitten.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(
        SidebarViewModel sidebarViewModel,
        RequestFileDetailsViewModel requestFileDetailsViewModel,
        HistoryViewModel historyViewModel)
    {
        SidebarViewModel = sidebarViewModel;
        RequestFileDetailsViewModel = requestFileDetailsViewModel;
        HistoryViewModel = historyViewModel;
    }

    public SidebarViewModel SidebarViewModel { get; set; }

    public RequestFileDetailsViewModel RequestFileDetailsViewModel { get; set; }
    public HistoryViewModel HistoryViewModel { get; set; }
}