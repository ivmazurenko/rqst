using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using kitten.Models;

namespace kitten.ViewModels;

public sealed class RequestDetailsViewModel : ViewModelBase, IDisposable
{
#if DEBUG
    public RequestDetailsViewModel()
    {
        this._text = "SOMETHING";
    }
#endif

    private readonly ISelectedRequestContext _selectedRequestContext;
    private Request? _request;
    private string? _text;

    public RequestDetailsViewModel(ISelectedRequestContext selectedRequestContext)
    {
        _selectedRequestContext = selectedRequestContext;
        _selectedRequestContext.Changed += OnSelectedRequestContextChanged;
        SendRequestCommand = new CommunityToolkit.Mvvm.Input.AsyncRelayCommand(async () =>
        {
            var requests = await new HttpFileParser().ParseHttpFile(this._request!.FullPath);
            using var httpClient = new HttpClient();

            foreach (var request in requests)
            {
                var meth = request.Method switch
                {
                    "GET" => HttpMethod.Get,
                    "POST" => HttpMethod.Post,
                    "OPTIONS" => HttpMethod.Options,
                    "PUT" => HttpMethod.Put,
                    "DELETE" => HttpMethod.Delete,
                    "HEAD" => HttpMethod.Head,
                    _ => throw new NotImplementedException(),
                };
                
                var httpRequest = new HttpRequestMessage(meth, request.Url);

                
                var requestResult = await httpClient.SendAsync(httpRequest);
                
                Console.WriteLine(requestResult.StatusCode);
                
                var content = await requestResult.Content.ReadAsStreamAsync();
                
                Console.WriteLine(content);
            }

        });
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

    public IRelayCommand SendRequestCommand { get; }

    public void Dispose()
    {
        _selectedRequestContext.Changed -= OnSelectedRequestContextChanged;
    }
}