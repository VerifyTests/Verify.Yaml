class YamlSequenceNodeConverter :
    WriteOnlyJsonConverter<YamlSequenceNode>
{
    public override void Write(VerifyJsonWriter writer, YamlSequenceNode node)
    {
        if (!Ancestors.TryEnter(writer, node))
        {
            return;
        }

        try
        {
            writer.WriteStartArray();
            foreach (var child in node.Children)
            {
                writer.Serialize(child);
            }
            writer.WriteEndArray();
        }
        finally
        {
            Ancestors.Exit();
        }
    }
}
