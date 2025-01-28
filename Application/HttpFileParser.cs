using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Domain;

namespace Application;

public class HttpFileParser : IHttpFileParser
{
    public async Task<List<Request>> ParseHttpFile(string filePath)
    {
        var lines = await File.ReadAllLinesAsync(filePath);

        var requests = ParseContent(lines);

        return requests;
    }

    public List<Request> ParseContent(string[] lines)
    {
        var requests = new List<Request>();
        Request currentRequest = null;

        var state = ProcessingStatus.Nothing;

        foreach (var line in lines)
            switch (state)
            {
                case ProcessingStatus.Nothing:
                    if (SupportedHttpMethods.All.Any(m => line.StartsWith(m)))
                    {
                        currentRequest = new Request();

                        var parts = line.Split([' '], 3);
                        currentRequest.Method = parts[0];
                        currentRequest.Url = parts[1];

                        state = ProcessingStatus.HeaderParsed;
                    }

                    break;
                case ProcessingStatus.HeaderParsed:
                    if (line.Contains(':'))
                    {
                        var headerParts = line.Split([':'], 2);
                        currentRequest.ThrowIfNull().AddHeader(
                            headerParts[0].Trim(),
                            headerParts[1].Trim()
                        );
                    }

                    if (string.IsNullOrWhiteSpace(line)) state = ProcessingStatus.WhitespaceFound;

                    break;

                case ProcessingStatus.WhitespaceFound:
                    if (SupportedHttpMethods.All.Any(m => line.StartsWith(m)))
                    {
                        requests.Add(currentRequest.ThrowIfNull());

                        currentRequest = new Request();

                        var parts = line.Split([' '], 3);
                        currentRequest.Method = parts[0];
                        currentRequest.Url = parts[1];

                        state = ProcessingStatus.HeaderParsed;
                    }
                    else
                    {
                        currentRequest.Body += line + Environment.NewLine;
                    }

                    break;
            }

        if (IsValid(currentRequest))
            requests.Add(currentRequest);

        return requests;
    }

    private static bool IsValid(Request request)
    {
        return !string.IsNullOrEmpty(request.Method) && !string.IsNullOrEmpty(request.Method);
    }

    private enum ProcessingStatus
    {
        Nothing,
        HeaderParsed,
        WhitespaceFound
    }
}