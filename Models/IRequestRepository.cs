using System.Collections.ObjectModel;

public interface IRequestRepository
{
    ObservableCollection<HttpFile> Requsts { get; }
}