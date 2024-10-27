using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace kitten.Models;

public class HttpFileParser : IHttpFileParser
{
    public async Task<List<Request>> ParseHttpFile(string filePath)
    {
        var requests = new List<Request>();
        var lines = await File.ReadAllLinesAsync(filePath);
        var currentRequest = new Request();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (currentRequest.IsValid())
                {
                    requests.Add(currentRequest);
                    currentRequest = new Request();
                }

                continue;
            }

            if (SupportedHttpMethods.All.Any(m => line.StartsWith(m)))
            {
                if (currentRequest.IsValid())
                {
                    requests.Add(currentRequest);
                    currentRequest = new Request();
                }

                var parts = line.Split(new[] { ' ' }, 3);
                currentRequest.Method = parts[0];
                currentRequest.Url = parts[1];
                if (parts.Length > 2)
                    currentRequest.Protocol = parts[2];
            }
            else if (currentRequest.Method != null)
            {
                if (line.Contains(":"))
                {
                    var headerParts = line.Split(new[] { ':' }, 2);
                    currentRequest.Headers[headerParts[0].Trim()] = headerParts[1].Trim();
                }
                else
                {
                    currentRequest.Body += line + "\n";
                }
            }
        }

        if (currentRequest.IsValid()) requests.Add(currentRequest);

        return requests;
    }
}

public interface IHttpFileParser
{
    Task<List<Request>> ParseHttpFile(string filePath);
}