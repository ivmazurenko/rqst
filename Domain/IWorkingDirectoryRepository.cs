using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Domain;

public interface IWorkingDirectoryRepository
{
    ObservableCollection<HttpFile> HttpFiles { get; }
    Task SetWorkingDirectory(string path);
}