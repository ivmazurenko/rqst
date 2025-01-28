using CommunityToolkit.Mvvm.Input;
using Domain;

namespace Application;

public class MainWindowViewModel : ViewModelBase
{
#if DEBUG
    public MainWindowViewModel()
    {
    }
#endif

    public MainWindowViewModel(
        IOpenFolderService openFolderService,
        IWorkingDirectoryRepository workingDirectoryRepository,
        SidebarViewModel sidebarViewModel,
        RequestFileDetailsViewModel requestFileDetailsViewModel,
        HistoryViewModel historyViewModel)
    {
        SidebarViewModel = sidebarViewModel;
        RequestFileDetailsViewModel = requestFileDetailsViewModel;
        HistoryViewModel = historyViewModel;

        OpenFolderCommand = new AsyncRelayCommand(async () =>
        {
            var path = await openFolderService.OpenFolderAsync();
            await workingDirectoryRepository.SetWorkingDirectory(path);
        });
    }

    public AsyncRelayCommand OpenFolderCommand { get; set; }
    public SidebarViewModel SidebarViewModel { get; set; }
    public RequestFileDetailsViewModel RequestFileDetailsViewModel { get; set; }
    public HistoryViewModel HistoryViewModel { get; set; }
}