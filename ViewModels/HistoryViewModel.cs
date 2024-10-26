using System;
using kitten.Models;

namespace kitten.ViewModels;

public class HistoryViewModel : ViewModelBase, IDisposable
{
    private readonly IHistoryRepository _historyRepository;
    private string _text;

#if DEBUG
    public HistoryViewModel()
    {
        _text = "{\"some\":\"other\"}";
    }

#endif

    public HistoryViewModel(IHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
        historyRepository.OnHistoryChanged += OnHistoryRepositoryOnHistoryChanged;
    }


    public string Text
    {
        get => _text;
        set => SetProperty(ref _text, value);
    }

    public void Dispose()
    {
        // TODO: unsubscribe
    }

    private void OnHistoryRepositoryOnHistoryChanged(RequestResult obj)
    {
        Text = obj.Body;
    }
}