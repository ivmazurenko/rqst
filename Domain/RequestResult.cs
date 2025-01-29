using System;
using System.Collections.Generic;
using System.Net;

namespace Domain;

public class RequestResult
{
    public required string Body { get; init; }
    public required TimeSpan Duration { get; init; }
    public required HttpStatusCode StatusCode { get; init; }
    public required List<KeyValuePair<string, IEnumerable<string>>> Headers { get; init; }
}