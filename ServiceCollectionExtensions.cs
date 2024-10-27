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
            .AddSingleton<ISelectedHttpFileContext, SelectedHttpFileContext>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<RequestFileDetailsViewModel>()
            .AddSingleton<HttpFileViewModelFactory>()
            .AddSingleton<RequestDetailsViewModelFactory>()
            .AddSingleton<IHttpFileParser, HttpFileParser>()
            .AddSingleton<IHistoryRepository, HistoryRepository>()
            .AddSingleton<HistoryViewModel>()
            .AddSingleton<IRequestSender, RequestSender>()
            .AddSingleton<SidebarViewModel>();
    }
}