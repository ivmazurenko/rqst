using System;
using System.Collections.ObjectModel;
using System.IO;

namespace Domain;

public class WorkingDirectoryRepository : IWorkingDirectoryRepository
{
    private string _workingDirectoryPath;

    public WorkingDirectoryRepository()
    {
        LoadHttpFilesIfNeed();
    }

    public void SetWorkingDirectory(string path)
    {
        if (Directory.Exists(path) == false) throw new InvalidOperationException("Directory does not exist");
        _workingDirectoryPath = path;
        LoadHttpFilesIfNeed();
    }

    public ObservableCollection<HttpFile> HttpFiles { get; } = new();

    private void LoadHttpFilesIfNeed()
    {
        if (Directory.Exists(_workingDirectoryPath))
        {
            var files = Directory.EnumerateFiles(_workingDirectoryPath);

            foreach (var file in files)
                HttpFiles.Add(new HttpFile
                {
                    FullPath = file
                });
        }
    }
}