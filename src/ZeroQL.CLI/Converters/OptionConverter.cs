using System.Globalization;
using CliFx;
using CliFx.Activation;
using ZeroQL.Core.Enums;

namespace ZeroQL.CLI.Converters;

public abstract class OptionConverter<T>(string optionName, ScalarInputConverter<T> innerConverter)
    : ScalarInputConverter<T>
{
    public override T Convert(string? rawValue)
    {
        try
        {
            return innerConverter.Convert(rawValue);
        }
        catch (Exception e) when (e is not CliFxException)
        {
            throw new CliFxException(
                $"""
                 Option {optionName} cannot be set from the provided argument(s):
                 <{rawValue}>
                 Error: {e.Message}
                 """,
                showHelp: true,
                innerException: e);
        }
    }
}

public class UrlConverter() : OptionConverter<Uri?>(
    "-u|--url",
    DelegateScalarInputConverter.Create<Uri?>(o => new Uri(o!)));

public class TimeoutConverter() : OptionConverter<int?>(
    "--timeout",
    NullableScalarInputConverter.Create(
        DelegateScalarInputConverter.Create(o => int.Parse(o!, CultureInfo.InvariantCulture))));

public class VisibilityConverter() : OptionConverter<ClientVisibility?>(
    "-v|--visibility",
    NullableScalarInputConverter.Create(new EnumScalarInputConverter<ClientVisibility>()));

public class NetstandardCompatibilityConverter() : OptionConverter<bool?>(
    "--netstandard-compatibility",
    NullableScalarInputConverter.Create(new BoolScalarInputConverter()));

public class ForceConverter() : OptionConverter<bool>(
    "-f|--force",
    new BoolScalarInputConverter());
