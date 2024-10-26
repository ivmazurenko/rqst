namespace kitten.ViewModels;

public class RequestListItemViewModel : ViewModelBase, ISelect
{
    private readonly Request _request;
    private readonly ISelectedRequestContext _selectedRequestContext;

    public RequestListItemViewModel(Request request, ISelectedRequestContext selectedRequestContext)
    {
        Title = request.FullPath;
        _request = request;
        _selectedRequestContext = selectedRequestContext;
    }

    public string Title { get; }

    public void Select()
    {
        _selectedRequestContext.Value = _request;
    }
}

public class RequestListItemViewModelFactory
{
    private readonly ISelectedRequestContext _selectedRequestContext;

    public RequestListItemViewModelFactory(ISelectedRequestContext selectedRequestContext)
    {
        _selectedRequestContext = selectedRequestContext;
    }

    public RequestListItemViewModel Create(Request request)
    {
        return new RequestListItemViewModel(request, _selectedRequestContext);
    }
}