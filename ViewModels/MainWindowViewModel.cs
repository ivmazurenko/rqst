namespace kitten.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(SidebarViewModel sidebarViewModel, RequestDetailsViewModel requestDetailsViewModel)
    {
        SidebarViewModel = sidebarViewModel;
        RequestDetailsViewModel = requestDetailsViewModel;
    }

    public SidebarViewModel SidebarViewModel { get; set; }

    public RequestDetailsViewModel RequestDetailsViewModel { get; set; }
}
