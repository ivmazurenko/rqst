using System;
using CommunityToolkit.Mvvm.Input;
using Domain;
using static Domain.Guard;

namespace Application;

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
        HeadersViewModel = new HeadersViewModel(request);
        Body = new BodyViewModel(request);

        SendRequestCommand = new AsyncRelayCommand(async () => await requestSender.Send(request));
        EnsureUiThread();
    }

    public HeadersViewModel HeadersViewModel { get; set; }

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

    public BodyViewModel Body { get; set; }

    public IRelayCommand SendRequestCommand { get; }

    public void Dispose()
    {
        HeadersViewModel.Dispose();
    }
}