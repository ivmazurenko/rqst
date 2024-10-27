using System;

namespace Domain;

public interface ISelectedHttpFileContext
{
    public HttpFile? Value { get; set; }
    public event Action<HttpFile?>? Changed;
}