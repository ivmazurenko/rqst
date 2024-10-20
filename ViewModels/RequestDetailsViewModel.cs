using System;
using System.IO;
using System.Threading.Tasks;

namespace kitten.ViewModels;

public class RequestDetailsViewModel : ViewModelBase, IDisposable
{
    private readonly ISelectedRequestContext _selectedRequestContext;
    private Request? _request;
    private string? _text;

    public RequestDetailsViewModel(ISelectedRequestContext selectedRequestContext)
    {
        _selectedRequestContext = selectedRequestContext;
        _selectedRequestContext.Changed += OnSelectedRequestContextChanged;

    }

    private void OnSelectedRequestContextChanged(Request? request)
    {
        Task.Run(async () =>
        {
            if (request != null)
            {
                var text = await File.ReadAllTextAsync(request.FullPath);
                Text = text;
            }
            _request = request;
        });
    }

    public string? Text
    {
        get => _text;
        set
        {
            _text = value;
            OnPropertyChanged(nameof(Text));
        }
    }

    public void Dispose()
    {
        _selectedRequestContext.Changed -= OnSelectedRequestContextChanged;
    }
}
