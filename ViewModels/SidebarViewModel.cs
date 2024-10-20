using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace kitten.ViewModels;

public class SidebarViewModel : ViewModelBase
{
    private readonly IRequestRepository _requestRepository;

    public SidebarViewModel(IRequestRepository requestRepository)
    {
        _requestRepository = requestRepository;
        RequestListItems = new ObservableCollection<RequestListItemViewModel>();

        _requestRepository.Requsts.CollectionChanged += OnRequestsCollectionChanged;

        foreach (var request in _requestRepository.Requsts)
        {
            RequestListItems.Add(new RequestListItemViewModel(request));
        }
    }

    public ObservableCollection<RequestListItemViewModel> RequestListItems { get; }

    private void OnRequestsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (Request request in e.NewItems)
            {
                RequestListItems.Add(new RequestListItemViewModel(request));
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

