using System.Collections.ObjectModel;

public interface IRequestRepository
{
    ObservableCollection<Request> Requsts { get; }
}
