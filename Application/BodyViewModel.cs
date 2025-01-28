using Domain;

namespace Application;

public class BodyViewModel : ViewModelBase
{
    private readonly Request _request;
    private string? _text;

#if DEBUG
    public BodyViewModel()
    {
        Text = "{}";
    }
#endif

    public BodyViewModel(Request request)
    {
        _request = request;
        _text = request.Body;
    }

    public string? Text
    {
        get => _text;
        set
        {
            if (SetProperty(ref _text, value)) _request.Body = value ?? "";
        }
    }
}