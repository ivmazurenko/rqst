using kitten.Models;

namespace kitten.ViewModels;

public class HttpFileViewModel : ViewModelBase, ISelect
{
    private readonly HttpFile _httpFile;
    private readonly ISelectedHttpFileContext _selectedHttpFileContext;

    public HttpFileViewModel(HttpFile httpFile, ISelectedHttpFileContext selectedHttpFileContext)
    {
        Title = httpFile.FullPath;
        _httpFile = httpFile;
        _selectedHttpFileContext = selectedHttpFileContext;
    }

    public string Title { get; }

    public void Select()
    {
        _selectedHttpFileContext.Value = _httpFile;
    }
}

public class HttpFileViewModelFactory
{
    private readonly ISelectedHttpFileContext _selectedHttpFileContext;

    public HttpFileViewModelFactory(ISelectedHttpFileContext selectedHttpFileContext)
    {
        _selectedHttpFileContext = selectedHttpFileContext;
    }

    public HttpFileViewModel Create(HttpFile httpFile)
    {
        return new HttpFileViewModel(httpFile, _selectedHttpFileContext);
    }
}