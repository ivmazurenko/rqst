using System.Text.Json;
using JsonValidator;

namespace Application.Tests;

public static class StringExtensions
{
    public static void ParseAndValidate(this string body, object p)
    {
        JsonDocument.Parse(body).ValidateMatch(p);
    }
}