using Domain;

namespace Application;

public class RequestDetailsViewModelFactory(IRequestSender requestSender)
{
    public RequestDetailsViewModel Create(Request request)
    {
        return new RequestDetailsViewModel(request, requestSender);
    }
}