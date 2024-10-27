using System;
using System.Net.Http;
using System.Threading.Tasks;
using kitten.Models;

namespace kitten.ViewModels;

public class RequestDetailsViewModelFactory(IRequestSender requestSender)
{
    public RequestDetailsViewModel Create(Request request)
    {
        return new RequestDetailsViewModel(request, requestSender);
    }
}

public interface IRequestSender
{
    public  Task<bool>Send(Request request);
}

public class RequestSender(IHistoryRepository historyRepository) : IRequestSender
{
    public async Task<bool> Send(Request request)
    {
        using var httpClient = new HttpClient();

        var meth = request.Method switch
        {
            SupportedHttpMethods.Get => HttpMethod.Get,
            SupportedHttpMethods.Post => HttpMethod.Post,
            SupportedHttpMethods.Options => HttpMethod.Options,
            SupportedHttpMethods.Put => HttpMethod.Put,
            SupportedHttpMethods.Delete => HttpMethod.Delete,
            SupportedHttpMethods.Head => HttpMethod.Head,
            SupportedHttpMethods.Patch => HttpMethod.Patch,
            _ => throw new NotImplementedException()
        };

        var httpRequest = new HttpRequestMessage(meth, request.Url);

        var requestResult = await httpClient.SendAsync(httpRequest);
        
        var content = await requestResult.Content.ReadAsStringAsync();

        historyRepository.Raise(new RequestResult { Body = content });

        return true;
    }
}