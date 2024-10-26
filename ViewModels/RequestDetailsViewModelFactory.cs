using kitten.Models;

namespace kitten.ViewModels;

public class RequestDetailsViewModelFactory(IHistoryRepository historyRepository)
{
    public RequestDetailsViewModel Create(Request request)
    {
        return new RequestDetailsViewModel(request, historyRepository);
    }
}