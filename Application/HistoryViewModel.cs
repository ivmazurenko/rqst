using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Domain;

namespace Application;

public class HistoryViewModel : ViewModelBase, IDisposable
{
    private readonly IHistoryRepository _historyRepository;
    private TimeSpan _duration;
    private List<ResponseHeaderViewModel> _headers;
    private HttpStatusCode _status;
    private string _text;

#if DEBUG
    public HistoryViewModel()
    {
        _text = "{\"some\":\"other\"}";
        _status = HttpStatusCode.OK;
        _duration = TimeSpan.Zero;
        _headers = new List<ResponseHeaderViewModel>
        {
            new() { Key = "Content-Type", Value = "application/json" },
            new() { Key = "Cache-Control", Value = "no-cache" }
        };
    }
#endif

    public HistoryViewModel(IHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
        _historyRepository.OnHistoryChanged += OnHistoryRepositoryOnHistoryChanged;
    }

    public string Text
    {
        get => _text;
        set => SetProperty(ref _text, value);
    }

    public HttpStatusCode Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public TimeSpan Duration
    {
        get => _duration;
        set => SetProperty(ref _duration, value);
    }

    public List<ResponseHeaderViewModel> Headers
    {
        get => _headers;
        set => SetProperty(ref _headers, value);
    }

    public void Dispose()
    {
        _historyRepository.OnHistoryChanged -= OnHistoryRepositoryOnHistoryChanged;
    }

    private void OnHistoryRepositoryOnHistoryChanged(RequestResult obj)
    {
        Status = obj.StatusCode;
        Text = obj.Body;
        Duration = obj.Duration;
        Headers = obj.Headers
            .Select(h => new ResponseHeaderViewModel
            {
                Key = h.Key,
                Value = string.Join(", ", h.Value)
            })
            .ToList();
    }
}

public class ResponseHeaderViewModel
{
    public string Key { get; set; }
    public string Value { get; set; }
}