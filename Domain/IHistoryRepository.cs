using System;

namespace Domain;

public interface IHistoryRepository
{
    public event Action<RequestResult> OnHistoryChanged;
    public void Raise(RequestResult requestResult);
}