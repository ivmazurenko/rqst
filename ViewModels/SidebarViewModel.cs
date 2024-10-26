using System.Collections.ObjectModel;
using System.Collections.Specialized;
using kitten.Models;

namespace kitten.ViewModels;

public class SidebarViewModel : ViewModelBase
{
    private readonly HttpFileViewModelFactory _httpFileViewModelFactory;
    private readonly IRequestRepository _requestRepository;

    public SidebarViewModel(IRequestRepository requestRepository,
        HttpFileViewModelFactory httpFileViewModelFactory)
    {
        _requestRepository = requestRepository;
        _httpFileViewModelFactory = httpFileViewModelFactory;
        _requestRepository.Requsts.CollectionChanged += OnRequestsCollectionChanged; // todo unsubscribes

        foreach (var request in _requestRepository.Requsts)
            RequestListItems.Add(_httpFileViewModelFactory.Create(request));
    }

    public ObservableCollection<HttpFileViewModel> RequestListItems { get; } = new();

    private void OnRequestsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
            foreach (HttpFile request in e.NewItems)
                RequestListItems.Add(_httpFileViewModelFactory.Create(request));

        if (e.OldItems != null)
        {
            /*
            foreach (Request request in e.OldItems)
            {
                var itemToRemove = RequestListItems.FirstOrDefault(item => item.Request.FullPath == request.FullPath);
                if (itemToRemove != null)
                {
                    RequestListItems.Remove(itemToRemove);
                }
            }
            */
        }
    }
}