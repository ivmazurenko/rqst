using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Domain;
using static Domain.Guard;

namespace Application;

public sealed class RequestFileDetailsViewModel : ViewModelBase, IDisposable
{
    private readonly IHttpFileParser _httpFileParser;
    private readonly RequestDetailsViewModelFactory _requestDetailsViewModelFactory;
    private readonly IThreadDispatcher _threadDispatcher;
    private readonly ISelectedHttpFileContext _selectedHttpFileContext;

#if DEBUG
    public RequestFileDetailsViewModel()
    {
    }
#endif

    public RequestFileDetailsViewModel(
        ISelectedHttpFileContext selectedHttpFileContext,
        RequestDetailsViewModelFactory requestDetailsViewModelFactory,
        IThreadDispatcher threadDispatcher,
        IHttpFileParser httpFileParser)
    {
        _selectedHttpFileContext = selectedHttpFileContext;
        _requestDetailsViewModelFactory = requestDetailsViewModelFactory;
        _threadDispatcher = threadDispatcher;
        _httpFileParser = httpFileParser;
        _selectedHttpFileContext.Changed += OnSelectedHttpFileContextChanged;
        EnsureUiThread();
    }

    public ObservableCollection<RequestDetailsViewModel> RequestDetailsViewModels { get; } = new();

    public void Dispose()
    {
        _selectedHttpFileContext.Changed -= OnSelectedHttpFileContextChanged;
    }

    private void OnSelectedHttpFileContextChanged(HttpFile? httpFile)
    {
        _ = LoadRequestsAsync(httpFile);
    }

    private async Task LoadRequestsAsync(HttpFile? httpFile)
    {
        if (httpFile != null)
        {
            var requests = await _httpFileParser.ParseHttpFile(httpFile.FullPath);

            _threadDispatcher.PostUi(() =>
            {
                foreach (var requestDetailsViewModel in RequestDetailsViewModels)
                {
                    requestDetailsViewModel.Dispose();
                }

                RequestDetailsViewModels.Clear();

                foreach (var request in requests)
                {
                    var viewModel = _requestDetailsViewModelFactory.Create(request);
                    RequestDetailsViewModels.Add(viewModel);
                }
            });
        }
    }
}