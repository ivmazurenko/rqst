using System;

namespace Domain;

public interface IThreadDispatcher
{
    void PostUi(Action action);
}