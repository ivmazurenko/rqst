using System;
using System.Net.Http;
using CommunityToolkit.Mvvm.Input;
using kitten.Models;

namespace kitten.ViewModels;

public sealed class RequestDetailsViewModel : ViewModelBase, IDisposable
{
    private string? _method;
    private string? _url;

#if DEBUG
    public RequestDetailsViewModel()
    {
        _url = "SOMETHING";
    }
#endif

    public RequestDetailsViewModel(Request request, IRequestSender requestSender)
    {
        Method = request.Method;
        Url = request.Url;

        SendRequestCommand = new AsyncRelayCommand(async () => await requestSender.Send(request));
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