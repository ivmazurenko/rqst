using System.Collections.ObjectModel;

namespace Domain;

public interface IWorkingDirectoryRepository
{
    ObservableCollection<HttpFile> HttpFiles { get; }
    void SetWorkingDirectory(string path);
}