using System.Collections.ObjectModel;
using System.IO;

public class RequestRepository : IRequestRepository
{
    ObservableCollection<Request> _requestsObservableCollection = new ObservableCollection<Request>();

    public RequestRepository()
    {
        var files = Directory.EnumerateFiles("/home/ivmazurenko/Рабочий стол");

        foreach (var file in files)
        {
            _requestsObservableCollection.Add(new Request
            {
                FullPath = file,
            });
        }
    }

    public ObservableCollection<Request> Requsts => _requestsObservableCollection;
}
