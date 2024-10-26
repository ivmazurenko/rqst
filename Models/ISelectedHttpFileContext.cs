using System;

namespace kitten.Models;

public interface ISelectedHttpFileContext
{
    public HttpFile? Value { get; set; }
    public event Action<HttpFile?>? Changed;
}