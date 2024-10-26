using System;
using System.Net.Http;
using CommunityToolkit.Mvvm.Input;
using kitten.Models;

namespace kitten.ViewModels;

public sealed class RequestDetailsViewModel : ViewModelBase, IDisposable
{
    private readonly IHistoryRepository _historyRepository;
    private string? _method;
    private string? _url;
#if DEBUG
    public RequestDetailsViewModel()
    {
        _url = "SOMETHING";
    }
#endif

    public RequestDetailsViewModel(Request request, IHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
        Method = request.Method;
        Url = request.Url;

        SendRequestCommand = new AsyncRelayCommand(async () =>
        {
            using var httpClient = new HttpClient();

            var meth = request.Method switch
            {
                "GET" => HttpMethod.Get,
                "POST" => HttpMethod.Post,
                "OPTIONS" => HttpMethod.Options,
                "PUT" => HttpMethod.Put,
                "DELETE" => HttpMethod.Delete,
                "HEAD" => HttpMethod.Head,
                _ => throw new NotImplementedException()
            };

            var httpRequest = new HttpRequestMessage(meth, request.Url);

            var requestResult = await httpClient.SendAsync(httpRequest);

            Console.WriteLine(requestResult.StatusCode);

            var content = await requestResult.Content.ReadAsStringAsync();

            _historyRepository.Raise(new RequestResult { Body = content });
        });
    }

    public string? Method
    {
        get => _method;
        set => SetProperty(ref _method, value);
    }

    public string? Url
    {
        get => _url;
        set => SetProperty(ref _url, value);
    }

    public IRelayCommand SendRequestCommand { get; }

    public void Dispose()
    {
    }
}