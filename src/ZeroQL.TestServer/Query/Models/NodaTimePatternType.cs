using System.Text.Json;
using HotChocolate.Features;
using HotChocolate.Language;
using HotChocolate.Text.Json;
using NodaTime;
using NodaTime.Text;

namespace ZeroQL.TestServer.Query.Models;

public abstract class NodaTimePatternType<T>(string name, IPattern<T> pattern)
    : ScalarType<T, StringValueNode>(name, BindingBehavior.Implicit)
    where T : struct
{
    protected override T OnCoerceInputLiteral(StringValueNode valueLiteral)
    {
        return pattern.Parse(valueLiteral.Value).Value;
    }

    protected override T OnCoerceInputValue(JsonElement inputValue, IFeatureProvider context)
    {
        return pattern.Parse(inputValue.GetString()!).Value;
    }

    protected override void OnCoerceOutputValue(T runtimeValue, ResultElement resultValue)
    {
        resultValue.SetStringValue(pattern.Format(runtimeValue));
    }

    protected override StringValueNode OnValueToLiteral(T runtimeValue)
    {
        return new StringValueNode(pattern.Format(runtimeValue));
    }
}

public sealed class InstantType() : NodaTimePatternType<Instant>("Instant", InstantPattern.ExtendedIso);

public sealed class ZonedDateTimeType() : NodaTimePatternType<ZonedDateTime>(
    "ZonedDateTime",
    ZonedDateTimePattern.CreateWithInvariantCulture(
        "uuuu'-'MM'-'dd'T'HH':'mm':'ss' 'z' 'o<g>",
        DateTimeZoneProviders.Tzdb));
