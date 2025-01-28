using Domain;
using Shouldly;

namespace Application.Tests;

public class HttpFileParserTests
{
    [Fact]
    public void ParsesGetRequest()
    {
        var content = """
                      GET https://pokeapi.co/api/v2/pokemon/ditto
                      """;

        var actual = Act(content);

        actual.Count.ShouldBe(1);
    }

    [Fact]
    public void Parses2Headers()
    {
        const string content =
            """
            GET https://pokeapi.co/api/v2/pokemon/ditto
            H1: A
            H2: B
            """;

        var actual = Act(content);

        actual.Single().Headers[0].Key.ShouldBe("H1");
        actual.Single().Headers[1].Key.ShouldBe("H2");

        actual.Single().Headers[0].Value.ShouldBe("A");
        actual.Single().Headers[1].Value.ShouldBe("B");
    }

    [Fact]
    public void ParsesBody()
    {
        const string content =
            """
            GET https://pokeapi.co/api/v2/pokemon/ditto

            {
              "a": "b"
            }
            """;

        var actual = Act(content);

        actual.Single().Body.ParseAndValidate(
            new
            {
                a = "b"
            });
    }

    [Fact]
    public void ParsesTwoRequests()
    {
        const string content =
            """
            GET https://pokeapi.co/api/v2/pokemon/ditto

            POST https://pokeapi.co/api/v2/pokemon/bulbasaur
            """;

        var actual = Act(content);

        actual.Count.ShouldBe(2);
        actual[0].Method.ShouldBe("GET");
        actual[1].Method.ShouldBe("POST");
    }

    private static List<Request> Act(string content)
    {
        var lines = content.Split([Environment.NewLine], StringSplitOptions.None);
        var actual = new HttpFileParser().ParseContent(lines);
        return actual;
    }
}