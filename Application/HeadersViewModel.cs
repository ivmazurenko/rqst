using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Domain;

namespace Application;

public class HeadersViewModel : ViewModelBase
{
    private readonly Request _request;
#if DEBUG
    public HeadersViewModel()
    {
        var viewModels = new List<HeaderViewModel>
        {
            new() { Key = "HeaderKey-1", Value = "HeaderValue-1" },
            new() { Key = "HeaderKey-2", Value = "HeaderValue-2" }
        };
        Collection = new ObservableCollection<HeaderViewModel>(viewModels);
    }
#endif

    public HeadersViewModel(Request request)
    {
        _request = request;
        Collection = new ObservableCollection<HeaderViewModel>();
        ReinitCollection();
        AddHeaderCommand = new AsyncRelayCommand(async () => { _request.AddHeader("", ""); });

        request.HeadersCountChanged += OnHeadersCountChanged;
    }

    private void ReinitCollection()
    {
        var viewModels = _request.Headers.Select(header => new HeaderViewModel(header));

        foreach (var viewModel in Collection)
        {
            viewModel.Dispose();
        }

        Collection.Clear();
        foreach (var viewModel in viewModels)
        {
            Collection.Add(viewModel);
        }
    }

    private void OnHeadersCountChanged()
    {
        ReinitCollection();
    }

    public ObservableCollection<HeaderViewModel> Collection { get; set; }
    public AsyncRelayCommand AddHeaderCommand { get; }

    public void Dispose()
    {
        _request.HeadersCountChanged += OnHeadersCountChanged;
    }
}