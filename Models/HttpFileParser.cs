using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace kitten.Models;

public class HttpFileParser : IHttpFileParser
{
    public  async Task<List<HttpRequest>> ParseHttpFile(string filePath)
    {
        var requests = new List<HttpRequest>();
        var lines = await File.ReadAllLinesAsync(filePath);
        var currentRequest = new HttpRequest();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (currentRequest.IsValid())
                {
                    requests.Add(currentRequest);
                    currentRequest = new HttpRequest();
                }
                continue;
            }

            if (line.StartsWith("GET") || line.StartsWith("POST") || line.StartsWith("PUT") || line.StartsWith("DELETE"))
            {
                if (currentRequest.IsValid())
                {
                    requests.Add(currentRequest);
                    currentRequest = new HttpRequest();
                }

                var parts = line.Split(new[] { ' ' }, 3);
                currentRequest.Method = parts[0];
                currentRequest.Url = parts[1];
                if(parts.Length >2)
                    currentRequest.Protocol = parts[2];
            }
            else if (currentRequest.Method != null)
            {
                if (line.Contains(":"))
                {
                    // Header line
                    var headerParts = line.Split(new[] { ':' }, 2);
                    currentRequest.Headers[headerParts[0].Trim()] = headerParts[1].Trim();
                }
                else
                {
                    currentRequest.Body += line + "\n";
                }
            }
        }

        if (currentRequest.IsValid())
        {
            requests.Add(currentRequest);
        }

        return requests;
    }

}

public interface IHttpFileParser
{
}