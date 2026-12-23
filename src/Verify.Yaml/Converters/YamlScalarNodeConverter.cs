class YamlScalarNodeConverter :
    WriteOnlyJsonConverter<YamlScalarNode>
{
    static Regex jsonNumber = new(@"\A-?(0|[1-9][0-9]*)(\.[0-9]+)?([eE][-+]?[0-9]+)?\z", RegexOptions.Compiled);

    public override void Write(VerifyJsonWriter writer, YamlScalarNode node)
    {
        var value = node.Value;
        if (value == null)
        {
            writer.WriteNull();
            return;
        }

        // Quoted and tagged scalars are strings, whatever they contain
        if (node.Style != ScalarStyle.Plain ||
            !node.Tag.IsEmpty)
        {
            writer.WriteValue(value);
            return;
        }

        if (value is "" or "~" or "null" or "Null" or "NULL")
        {
            writer.WriteNull();
            return;
        }

        // Only strict json quotes strings, so it is the only output where these types are visible
        if (writer.QuoteValue)
        {
            if (value is "true" or "True" or "TRUE")
            {
                writer.WriteValue(true);
                return;
            }

            if (value is "false" or "False" or "FALSE")
            {
                writer.WriteValue(false);
                return;
            }

            // Written raw so that 1.10 is not changed to 1.1. Yaml numbers that are not valid json,
            // for example 0x1F and .inf, are left as strings.
            if (jsonNumber.IsMatch(value))
            {
                writer.WriteRawValue(value);
                return;
            }
        }

        writer.WriteValue(value);
    }
}
