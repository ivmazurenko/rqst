using System;
using System.Diagnostics;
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

        var stopwatch = new Stopwatch();
        stopwatch.Start();

        var httpResponseMessage = await httpClient.SendAsync(httpRequest);

        var duration = stopwatch.Elapsed;

        var content = await httpResponseMessage.Content.ReadAsStringAsync();

        var headers = httpResponseMessage.Headers.ToList();

        historyRepository.Raise(new RequestResult
        {
            Body = content,
            Duration = duration,
            StatusCode = httpResponseMessage.StatusCode,
            Headers = headers
        });

        return true;
    }
}