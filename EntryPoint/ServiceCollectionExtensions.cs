using Application;
using Domain;
using Microsoft.Extensions.DependencyInjection;

namespace EntryPoint;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        collection
            .AddSingleton<IWorkingDirectoryRepository, WorkingDirectoryRepository>()
            .AddSingleton(typeof(MementoService<>))
            .AddSingleton<ISelectedHttpFileContext, SelectedHttpFileContext>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<RequestFileDetailsViewModel>()
            .AddSingleton<HttpFileViewModelFactory>()
            .AddSingleton<RequestDetailsViewModelFactory>()
            .AddSingleton<IHttpFileParser, HttpFileParser>()
            .AddSingleton<IHistoryRepository, HistoryRepository>()
            .AddSingleton<HistoryViewModel>()
            .AddSingleton<IRequestSender, RequestSender>()
            .AddTransient<IOpenFolderService, OpenFolderService>()
            .AddSingleton<IThreadDispatcher, ThreadDispatcher>()
            .AddSingleton<RequestFileSelectorViewModel>();
    }
}