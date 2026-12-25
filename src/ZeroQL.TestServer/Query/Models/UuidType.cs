using System.Text.Json;
using HotChocolate.Features;
using HotChocolate.Language;
using HotChocolate.Text.Json;

namespace ZeroQL.TestServer.Query.Models;

public record Uuid(string Value);
public sealed class UuidType : ScalarType<Uuid, StringValueNode>
{
    public UuidType()
        : base("uuid")
    {
    }

    protected override Uuid OnCoerceInputLiteral(StringValueNode valueLiteral)
    {
        return new Uuid(valueLiteral.Value);
    }

    protected override Uuid OnCoerceInputValue(JsonElement inputValue, IFeatureProvider context)
    {
        return new Uuid(inputValue.GetString()!);
    }

    protected override void OnCoerceOutputValue(Uuid runtimeValue, ResultElement resultValue)
    {
        resultValue.SetStringValue(runtimeValue.Value);
    }

    protected override StringValueNode OnValueToLiteral(Uuid runtimeValue)
    {
        return new StringValueNode(runtimeValue.Value);
    }
}
