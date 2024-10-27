using System.Threading.Tasks;

namespace Domain;

public interface IOpenFolderService

{
    Task<string> OpenFolderAsync();
}