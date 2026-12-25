using System.Runtime.CompilerServices;
using DiffEngine;

namespace ZeroQL.Tests;

public static class VerifyModuleInitializer
{
    [ModuleInitializer]
    public static void Init()
    {
        DiffRunner.Disabled = true;
        VerifySystemJson.Initialize();
        VerifierSettings.IgnoreMember(nameof(GraphQLResult<Unit>.HttpResponseMessage));
    }
}