using System.Collections.ObjectModel;

namespace kitten.Models;

public interface IRequestRepository
{
    ObservableCollection<HttpFile> Requsts { get; }
}