class YamlMappingNodeConverter :
    WriteOnlyJsonConverter<YamlMappingNode>
{
    public override void Write(VerifyJsonWriter writer, YamlMappingNode node)
    {
        if (!Ancestors.TryEnter(writer, node))
        {
            return;
        }

        try
        {
            writer.WriteStartObject();

            foreach (var (key, value) in node)
            {
                var name = key.ToString();
                writer.WriteMember(node, value, name);
            }

            writer.WriteEndObject();
        }
        finally
        {
            Ancestors.Exit();
        }
    }
}
