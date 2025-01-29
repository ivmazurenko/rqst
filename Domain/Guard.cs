using System;
using System.Threading;

namespace Domain;

public static class Guard
{
    private static int _uiThreadId;

    public static void InitializeUiThread()
    {
        _uiThreadId = Thread.CurrentThread.ManagedThreadId;
    }

    public static void EnsureUiThread()
    {
#if DEBUG
        var currentThreadManagedThreadId = Thread.CurrentThread.ManagedThreadId;
        if (currentThreadManagedThreadId != _uiThreadId)
        {
            throw new InvalidOperationException(
                $"This code must be invoked in UI thread ({_uiThreadId}), but invoked in other thread ({currentThreadManagedThreadId})");
        }
#endif
    }
}