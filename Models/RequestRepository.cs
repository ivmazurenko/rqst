using System.Collections.ObjectModel;
using System.IO;

namespace kitten.Models;

public class RequestRepository : IRequestRepository
{
    public RequestRepository()
    {
        var files = Directory.EnumerateFiles("/home/ivmazurenko/Рабочий стол");

        foreach (var file in files)
            Requsts.Add(new HttpFile
            {
                FullPath = file
            });
    }

    public ObservableCollection<HttpFile> Requsts { get; } = new();
}