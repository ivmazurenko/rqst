using System.Collections.ObjectModel;
using System.IO;

public class RequestRepository : IRequestRepository
{
    public RequestRepository()
    {
        var files = Directory.EnumerateFiles("/home/ivmazurenko/Рабочий стол");

        foreach (var file in files)
            Requsts.Add(new Request
            {
                FullPath = file
            });
    }

    public ObservableCollection<Request> Requsts { get; } = new();
}