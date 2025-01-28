using System;
using CommunityToolkit.Mvvm.Input;
using Domain;

namespace Application;

public class HeaderViewModel : ViewModelBase, IDisposable
{
    private readonly Header _header;
    private string _key = "";
    private string _value = "";

#if DEBUG
    public HeaderViewModel()
    {
    }
#endif

    public HeaderViewModel(Header header)
    {
        _header = header;
        _key = header.Key;
        _value = header.Value;
        RemoveCommand = new AsyncRelayCommand(async () => header.Remove());
    }

    public string Key
    {
        get => _key;
        set
        {
            if (SetProperty(ref _key, value))
                _header.Change(_key, _value);
        }
    }

    public string Value
    {
        get => _value;
        set
        {
            if (SetProperty(ref _value, value))
                _header.Change(_key, _value);
        }
    }

    public AsyncRelayCommand RemoveCommand { get; }

    public void Dispose()
    {
    }
}