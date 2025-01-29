using System;
using Domain;

namespace EntryPoint;

public class ThreadDispatcher : IThreadDispatcher
{
    public void PostUi(Action action)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(action);
    }
}