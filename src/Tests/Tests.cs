public class Tests
{
    string yaml =
        """
        node:
          original: http://www.foo.com/
          short: foo
          error:
            code: 0
            msg: No action taken
        """;

    YamlDocument document;
    YamlStream stream;
    YamlMappingNode mappingNode;

    public Tests()
    {
        var input = new StringReader(yaml);
        stream = new();
        stream.Load(input);
        document = stream.Documents[0];
        mappingNode = (YamlMappingNode) document.RootNode;
    }

    [Test]
    public Task Document() =>
        Verify(document);

    [Test]
    public Task ScrubMember() =>
        Verify(document)
            .ScrubMember("short");

    [Test]
    public Task IgnoreMember() =>
        Verify(document)
            .IgnoreMember("short");

    [Test]
    public Task YamlStream() =>
        Verify(stream);

    [Test]
    public Task YamlNode()
    {
        var pair = mappingNode.Children[0];
        var node = pair.Value;
        return Verify(node);
    }

    [Test]
    public Task YamlMappingNode() =>
        Verify(mappingNode);

    [Test]
    public Task Order() =>
        Verify(
            Load(
                """
                scalars:
                  - first
                  - second
                  - third
                mappings:
                  - id: 1
                    name: a
                  - id: 2
                    name: b
                ---
                second: document
                """));

    [Test]
    public Task RecursiveAnchors() =>
        Verify(
            Load(
                """
                &mapping
                self: *mapping
                ---
                &sequence
                - *sequence
                ---
                &root
                child:
                  root: *root
                  items:
                    - *root
                """));

    [Test]
    public Task RepeatedAliases() =>
        Verify(
            Load(
                """
                base: &base
                  key: value
                first: *base
                second:
                  - *base
                  - *base
                """));

    [Test]
    public Task ScrubKeys() =>
        Verify(
                Load(
                    """
                    123e4567-e89b-12d3-a456-426614174000: 123e4567-e89b-12d3-a456-426614174000
                    1/10/2023: 1/10/2023
                    user 123e4567-e89b-12d3-a456-426614174000: inline
                    plain: value
                    """))
            .ScrubInlineGuids();

    [Test]
    public Task ScrubAndIgnoreMemberWithScrubbableKey() =>
        Verify(
                Load(
                    """
                    123e4567-e89b-12d3-a456-426614174000: ignored
                    1/10/2023: scrubbed
                    plain: value
                    """))
            .IgnoreMember("123e4567-e89b-12d3-a456-426614174000")
            .ScrubMember("1/10/2023");

    static string scalars =
        """
        nulls:
          empty:
          tilde: ~
          word: null
          list:
            - ~
            - last
        notNulls:
          quotedEmpty: ""
          quotedTilde: "~"
          tagged: !!str null
        bools:
          lower: true
          upper: FALSE
          quoted: "true"
        numbers:
          integer: 1
          negative: -12
          decimal: 1.10
          exponent: 1e3
          quoted: "1.10"
          tagged: !!str 1
        notJsonNumbers:
          hex: 0x1F
          leadingZero: 012
          infinity: .inf
          version: 1.2.3
        """;

    [Test]
    public Task Scalars() =>
        Verify(Load(scalars));

    [Test]
    public Task ScalarsStrictJson() =>
        Verify(Load(scalars))
            .UseStrictJson();

    static YamlStream Load(string yaml)
    {
        var stream = new YamlStream();
        stream.Load(new StringReader(yaml));
        return stream;
    }
}
