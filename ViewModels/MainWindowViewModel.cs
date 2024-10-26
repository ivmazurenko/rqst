namespace kitten.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(SidebarViewModel sidebarViewModel,
        RequestFileDetailsViewModel requestFileDetailsViewModel)
    {
        SidebarViewModel = sidebarViewModel;
        RequestFileDetailsViewModel = requestFileDetailsViewModel;
    }

    public SidebarViewModel SidebarViewModel { get; set; }

    public RequestFileDetailsViewModel RequestFileDetailsViewModel { get; set; }
}