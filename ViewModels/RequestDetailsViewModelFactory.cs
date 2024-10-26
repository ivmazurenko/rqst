using kitten.Models;

namespace kitten.ViewModels;

public class RequestDetailsViewModelFactory
{
    public RequestDetailsViewModel Create(Request request)
    {
        return new RequestDetailsViewModel(request);
    }
}