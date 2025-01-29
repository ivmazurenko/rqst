using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Domain;

namespace Application;

public class RequestFileSelectorViewModel : ViewModelBase
{
    private readonly HttpFileViewModelFactory _httpFileViewModelFactory;
    private readonly IWorkingDirectoryRepository _workingDirectoryRepository;

    #region DEBUG

    public RequestFileSelectorViewModel()
    {
    }

    #endregion

    public RequestFileSelectorViewModel(IWorkingDirectoryRepository workingDirectoryRepository,
        HttpFileViewModelFactory httpFileViewModelFactory)
    {
        _workingDirectoryRepository = workingDirectoryRepository;
        _httpFileViewModelFactory = httpFileViewModelFactory;
        _workingDirectoryRepository.HttpFiles.CollectionChanged += OnRequestsCollectionChanged; // todo unsubscribes

        foreach (var httpFile in _workingDirectoryRepository.HttpFiles)
            RequestListItems.Add(_httpFileViewModelFactory.Create(httpFile));
    }

    public ObservableCollection<HttpFileViewModel> RequestListItems { get; } = new();

    private void OnRequestsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (HttpFile httpFile in e.NewItems)
            {
                RequestListItems.Add(_httpFileViewModelFactory.Create(httpFile));
            }
        }

        if (e.OldItems != null)
        {
            foreach (HttpFile httpFile in e.OldItems)
            {
                var itemToRemove = RequestListItems.FirstOrDefault(item => item.Title == httpFile.FullPath);
                if (itemToRemove != null)
                {
                    RequestListItems.Remove(itemToRemove);
                }
            }
        }
    }
}