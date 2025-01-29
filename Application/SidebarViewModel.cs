using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Domain;

namespace Application;

public class SidebarViewModel : ViewModelBase
{
    private readonly HttpFileViewModelFactory _httpFileViewModelFactory;
    private readonly IWorkingDirectoryRepository _workingDirectoryRepository;

    #region DEBUG

    public SidebarViewModel()
    {
    }

    #endregion

    public SidebarViewModel(IWorkingDirectoryRepository workingDirectoryRepository,
        HttpFileViewModelFactory httpFileViewModelFactory)
    {
        _workingDirectoryRepository = workingDirectoryRepository;
        _httpFileViewModelFactory = httpFileViewModelFactory;
        _workingDirectoryRepository.HttpFiles.CollectionChanged += OnRequestsCollectionChanged; // todo unsubscribes

        foreach (var request in _workingDirectoryRepository.HttpFiles)
            RequestListItems.Add(_httpFileViewModelFactory.Create(request));
    }

    public ObservableCollection<HttpFileViewModel> RequestListItems { get; } = new();

    private void OnRequestsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (HttpFile request in e.NewItems)
            {
                RequestListItems.Add(_httpFileViewModelFactory.Create(request));
            }
        }

        if (e.OldItems != null)
        {
            foreach (HttpFile request in e.OldItems)
            {
                var itemToRemove = RequestListItems.FirstOrDefault(item => item.Title == request.FullPath);
                if (itemToRemove != null)
                {
                    RequestListItems.Remove(itemToRemove);
                }
            }
        }
    }
}