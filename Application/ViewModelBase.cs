using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using static Domain.Guard;

namespace Application;

public class ViewModelBase : ObservableObject
{
    protected override void OnPropertyChanging(PropertyChangingEventArgs e)
    {
        EnsureUiThread();
        base.OnPropertyChanging(e);
    }
}