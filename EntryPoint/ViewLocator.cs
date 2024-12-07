using System;
using Application;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace EntryPoint;

public class ViewLocator : IDataTemplate
{
    public Control? Build(object? data)
    {
        if (data is null)
            return null;

        var control = data switch
        {
            RequestDetailsViewModel vm => new Views.RequestDetailsView(),
            _ => throw new ArgumentOutOfRangeException(nameof(data), data, null)
        };
        
        control.DataContext = data;

        return control;
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}