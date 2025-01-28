using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Domain;

namespace Application;

public class RequestSender(IHistoryRepository historyRepository) : IRequestSender
{
    public async Task<bool> Send(Request request)
    {
        using var httpClient = new HttpClient();

        var httpMethod = request.Method switch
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

        var httpRequest = new HttpRequestMessage(httpMethod, request.Url);

        foreach (var header in request.Headers.Where(k => string.IsNullOrEmpty(k.Key) == false))
            httpRequest.Headers.Add(header.Key, header.Value);

        var requestResult = await httpClient.SendAsync(httpRequest);

        var content = await requestResult.Content.ReadAsStringAsync();

        historyRepository.Raise(new RequestResult { Body = content });

        return true;
    }
}