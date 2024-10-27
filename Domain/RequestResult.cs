using System;
using System.Net;

namespace Domain;

public class RequestResult
{
    public string Body;
    public TimeSpan Duration;
    public HttpStatusCode StatusCode;
}