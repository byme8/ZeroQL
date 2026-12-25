using CliFx;
using CliFx.Activation;

namespace ZeroQL.CLI.Converters;

public class HeaderConverter : SequenceInputConverter<KeyValuePair<string, string>[]>
{
    public override KeyValuePair<string, string>[] Convert(IReadOnlyList<string> rawValues)
    {
        return rawValues.Select(ParseHeader).ToArray();
    }

    private static KeyValuePair<string, string> ParseHeader(string rawValue)
    {
        var split = rawValue.Split('=', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (split.Length == 2)
        {
            return new KeyValuePair<string, string>(split[0], split[1]);
        }

        throw new CliFxException($"Invalid header format: {rawValue}");
    }
}
