namespace kitten.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(SidebarViewModel sidebarViewModel)
    {
        SidebarViewModel = sidebarViewModel;
    }

    public SidebarViewModel SidebarViewModel { get; set; }

    public RequestDetailsViewModel RequestDetailsViewModel { get; set; } = new RequestDetailsViewModel();
}
