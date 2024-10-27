using System;

namespace Domain;

public class HistoryRepository : IHistoryRepository
{
    public event Action<RequestResult>? OnHistoryChanged;

    public void Raise(RequestResult requestResult)
    {
        OnHistoryChanged?.Invoke(requestResult);
    }
}