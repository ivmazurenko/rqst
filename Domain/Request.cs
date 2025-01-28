using System;
using System.Collections.Generic;

namespace Domain;

public class Request
{
    public string Method { get; set; }
    public string Url { get; set; }
    public string Protocol { get; set; }
    public List<Header> Headers { get; set; } = new();
    public string Body { get; set; } = string.Empty;

    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Method) && !string.IsNullOrEmpty(Url);
    }

    public void AddHeader(string key, string value)
    {
        var requestHeader = new Header { Key = key, Value = value, Request = this };
        Headers.Add(requestHeader);

        HeadersCountChanged?.Invoke();
    }

    public event Action? HeadersCountChanged;

    public void RemoveHeader(Header header)
    {
        if (Headers.Contains(header))
            Headers.Remove(header);

        HeadersCountChanged?.Invoke();
    }
}