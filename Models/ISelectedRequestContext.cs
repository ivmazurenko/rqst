using System;

public interface ISelectedRequestContext
{
    public Request? Value { get; set; }
    public event Action<Request?>? Changed;
}