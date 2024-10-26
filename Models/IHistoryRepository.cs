using System;

namespace kitten.Models;

public interface IHistoryRepository
{
    public event Action<RequestResult> OnHistoryChanged;
    public void Raise(RequestResult requestResult);
}