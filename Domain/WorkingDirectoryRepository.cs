using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace Domain;

public class WorkingDirectoryRepository : IWorkingDirectoryRepository
{
    private readonly MementoService<WorkingDirectoryRepositoryMemento> _mementoService;

    public WorkingDirectoryRepository(MementoService<WorkingDirectoryRepositoryMemento> mementoService)
    {
        _mementoService = mementoService;

        Task.Run(async () =>
        {
            var memento = await _mementoService.Get();
            LoadHttpFilesIfNeed(memento.Path);
        });
    }

    public async Task SetWorkingDirectory(string path)
    {
        if (Directory.Exists(path) == false) throw new InvalidOperationException("Directory does not exist");

        await _mementoService.Change(x => x.Path = path);

        LoadHttpFilesIfNeed(path);
    }

    public ObservableCollection<HttpFile> HttpFiles { get; } = new();

    private void LoadHttpFilesIfNeed(string? mementoPath)
    {
        if (Directory.Exists(mementoPath))
        {
            var files = Directory.EnumerateFiles(mementoPath);

            foreach (var file in files)
                HttpFiles.Add(new HttpFile
                {
                    FullPath = file
                });
        }
    }
}