using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using kitten.Models;

namespace kitten.ViewModels;

public sealed class RequestFileDetailsViewModel : ViewModelBase, IDisposable
{
    private readonly IHttpFileParser _httpFileParser;
    private readonly RequestDetailsViewModelFactory _requestDetailsViewModelFactory;
    private readonly ISelectedHttpFileContext _selectedHttpFileContext;

#if DEBUG
    public RequestFileDetailsViewModel()
    {
    }
#endif

    public RequestFileDetailsViewModel(
        ISelectedHttpFileContext selectedHttpFileContext,
        RequestDetailsViewModelFactory requestDetailsViewModelFactory,
        IHttpFileParser httpFileParser)
    {
        _selectedHttpFileContext = selectedHttpFileContext;
        _requestDetailsViewModelFactory = requestDetailsViewModelFactory;
        _httpFileParser = httpFileParser;
        _selectedHttpFileContext.Changed += OnSelectedHttpFileContextChanged;
    }

    public ObservableCollection<RequestDetailsViewModel> RequestDetailsViewModels { get; } = new();

    public void Dispose()
    {
        _selectedHttpFileContext.Changed -= OnSelectedHttpFileContextChanged;
    }

    private void OnSelectedHttpFileContextChanged(HttpFile? httpFile)
    {
        Task.Run(async () =>
        {
            if (httpFile != null)
            {
                var requests = await _httpFileParser.ParseHttpFile(httpFile.FullPath);

                foreach (var requestDetailsViewModel in RequestDetailsViewModels) requestDetailsViewModel.Dispose();

                RequestDetailsViewModels.Clear();
                foreach (var request in requests)
                {
                    var viewModel = _requestDetailsViewModelFactory.Create(request);

                    RequestDetailsViewModels.Add(viewModel);
                }
            }
            // TODO: Handle null
        });
    }
}