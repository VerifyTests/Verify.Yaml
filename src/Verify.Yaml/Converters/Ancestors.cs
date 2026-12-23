// Tracks the nodes currently being written, so a recursive anchor is written as a marker instead
// of overflowing the stack. Argon has its own loop detection, but each call to
// VerifyJsonWriter.Serialize starts a new one, so it never sees the loop.
static class Ancestors
{
    // Serialization is synchronous, so the nodes being written all belong to the current thread
    [ThreadStatic]
    static List<YamlNode>? nodes;

    public static bool TryEnter(VerifyJsonWriter writer, YamlNode node)
    {
        nodes ??= [];

        for (var i = nodes.Count - 1; i >= 0; i--)
        {
            // YamlNode.Equals compares contents, which would recurse forever
            if (!ReferenceEquals(nodes[i], node))
            {
                continue;
            }

            // $parentValue is what VerifyJsonWriter.WriteMember writes for a member that is its own parent
            var marker = i == nodes.Count - 1 ? "$parentValue" : "$ancestorValue";
            writer.WriteRawValueIfNoStrict(marker);
            return false;
        }

        nodes.Add(node);
        return true;
    }

    public static void Exit() =>
        nodes!.RemoveAt(nodes.Count - 1);
}
