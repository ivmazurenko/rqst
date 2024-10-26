using kitten.Models;
using kitten.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace kitten;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        collection
            .AddSingleton<IRequestRepository, RequestRepository>()
            .AddSingleton<ISelectedRequestContext, SelectedRequestContext>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<RequestFileDetailsViewModel>()
            .AddSingleton<RequestListItemViewModelFactory>()
            .AddSingleton<SidebarViewModel>();
    }
}