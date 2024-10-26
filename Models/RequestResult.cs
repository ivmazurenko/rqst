using System;
using System.Net;

namespace kitten.Models;

public class RequestResult
{
    public string Body;
    public TimeSpan Duration;
    public HttpStatusCode StatusCode;
}