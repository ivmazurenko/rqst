using System;
using Avalonia.Threading;
using Domain;

namespace EntryPoint;

public class ThreadDispatcher : IThreadDispatcher
{
    public void PostUi(Action action)
    {
        Dispatcher.UIThread.Post(action);
    }
}