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

            var contract = (JsonDictionaryContract) writer.Serializer.ContractResolver!.ResolveContract(typeof(Dictionary<string, object>));
            foreach (var (key, value) in node)
            {
                var name = ScrubKey(writer, contract, key.ToString());
                writer.WriteMember(node, value, name);
            }

            writer.WriteEndObject();
        }
        finally
        {
            Ancestors.Exit();
        }
    }

    // WriteMember writes names as is. Verify scrubs dictionary keys through the interceptor on its
    // dictionary contract, so use that to have mapping keys scrubbed the same way.
    static string ScrubKey(VerifyJsonWriter writer, JsonDictionaryContract contract, string name)
    {
        var result = contract.InterceptSerializeItem(writer, name, null);

        // Not replaced when the name is an ignored or scrubbed member, which WriteMember handles
        if (result.ShouldReplaceKey)
        {
            return result.ReplacementKey;
        }

        return name;
    }
}
