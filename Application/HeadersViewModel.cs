using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Domain;

namespace Application;

public class HeadersViewModel : ViewModelBase
{
#if DEBUG

    public HeadersViewModel()
    {
        var viewModels =
            new List<HeaderViewModel>
            {
                new() { Key = "HeaderKey-1", Value = "HeaderValue-1" },
                new() { Key = "HeaderKey-2", Value = "HeaderValue-2" }
            };

        Collection = new ObservableCollection<HeaderViewModel>(viewModels);
    }

#endif

    public HeadersViewModel(Request request)
    {
        var viewModels = request.Headers.Select(header => new HeaderViewModel(header));

        Collection = new ObservableCollection<HeaderViewModel>(viewModels);
        AddHeaderCommand = new AsyncRelayCommand(async () =>
        {
            var header = request.AddHeader("", "");
            Collection.Add(new HeaderViewModel(header));
        });
    }

    public ObservableCollection<HeaderViewModel> Collection { get; set; }
    public AsyncRelayCommand AddHeaderCommand { get; }
}