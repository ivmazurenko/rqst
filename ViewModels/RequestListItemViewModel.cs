namespace kitten.ViewModels;
public class RequestListItemViewModel : ViewModelBase
{
    public RequestListItemViewModel(Request request)
    {

        Title = request.FullPath;
    }

    public string Title { get; }
}