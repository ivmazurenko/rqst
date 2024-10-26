using System.Collections.Generic;

namespace kitten.Models;

public class Request
{
    public string Method { get; set; }
    public string Url { get; set; }
    public string Protocol { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = string.Empty;

    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Method) && !string.IsNullOrEmpty(Url);
    }
}

public enum Method
{
    GET,
    PUT,
    POST,
    DELETE,
    OPTIONS
}