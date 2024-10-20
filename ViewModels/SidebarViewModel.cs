using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace kitten.ViewModels;

public class SidebarViewModel : ViewModelBase
{
    private readonly IRequestRepository _requestRepository;
    RequestListItemViewModelFactory _requestListItemViewModelFactory;

    public SidebarViewModel(IRequestRepository requestRepository, RequestListItemViewModelFactory requestListItemViewModelFactory)
    {
        _requestRepository = requestRepository;
        _requestListItemViewModelFactory = requestListItemViewModelFactory;
        _requestRepository.Requsts.CollectionChanged += OnRequestsCollectionChanged; // todo unsubscribes

        foreach (var request in _requestRepository.Requsts)
        {
            RequestListItems.Add(_requestListItemViewModelFactory.Create(request));
        }
    }

    public ObservableCollection<RequestListItemViewModel> RequestListItems { get; } = new ObservableCollection<RequestListItemViewModel>();

    private void OnRequestsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (Request request in e.NewItems)
            {
                RequestListItems.Add(_requestListItemViewModelFactory.Create(request));
            }
        }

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

