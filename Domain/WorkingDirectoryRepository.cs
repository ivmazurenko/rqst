using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace Domain;

public class WorkingDirectoryRepository : IWorkingDirectoryRepository
{
    private readonly MementoService<WorkingDirectoryRepositoryMemento> _mementoService;
    private readonly IThreadDispatcher _threadDispatcher;

    public WorkingDirectoryRepository(MementoService<WorkingDirectoryRepositoryMemento> mementoService,
        IThreadDispatcher threadDispatcher)
    {
        _mementoService = mementoService;
        _threadDispatcher = threadDispatcher;

        _ = InitializeAsync();
    }

    public async Task SetWorkingDirectory(string path)
    {
        if (Directory.Exists(path) == false) throw new InvalidOperationException("Directory does not exist");

        await _mementoService.Change(x => x.Path = path);

        LoadHttpFilesIfNeed(path);
    }

    public ObservableCollection<HttpFile> HttpFiles { get; } = new();

    private async Task InitializeAsync()
    {
        var memento = await _mementoService.Get();
        _threadDispatcher.PostUi(() => LoadHttpFilesIfNeed(memento.Path));
    }

    private void LoadHttpFilesIfNeed(string? mementoPath)
    {
        if (Directory.Exists(mementoPath))
        {
            var files = Directory.EnumerateFiles(mementoPath);

            _threadDispatcher.PostUi(() =>
            {
                HttpFiles.Clear();
                foreach (var file in files)
                    HttpFiles.Add(new HttpFile { FullPath = file });
            });
        }
    }
}