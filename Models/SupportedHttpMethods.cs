namespace kitten.Models;

public static class SupportedHttpMethods
{
    public const string Get = "GET";
    public const string Post = "POST";
    public const string Put = "PUT";
    public const string Delete = "DELETE";
    public const string Head = "HEAD";
    public const string Options = "OPTIONS";
    public const string Patch = "PATCH";

    public static string[] All { get; } = [Get, Post, Put, Delete, Head, Options, Patch];
}