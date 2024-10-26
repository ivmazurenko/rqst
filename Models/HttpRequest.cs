using System.Collections.Generic;

namespace kitten.Models;

public class HttpRequest
{
    public string Method { get; set; }
    public string Url { get; set; }
    public string Protocol { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    public string Body { get; set; } = string.Empty;

    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Method) && !string.IsNullOrEmpty(Url);
    }
}

public enum Meth
{
    GET,
    PUT,
    POST,
    DELETE,
    OPTIONS,
}