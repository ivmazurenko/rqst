using System;

namespace kitten.Models;

public class SelectedHttpFileContext : ISelectedHttpFileContext
{
    private HttpFile? _value;

    public HttpFile? Value
    {
        get => _value;
        set
        {
            _value = value;
            Changed?.Invoke(value);
        }
    }

    public event Action<HttpFile?>? Changed;
}