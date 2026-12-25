using CliFx;
using ZeroQL.CLI.Commands;

await new CommandLineApplicationBuilder()
    .SetExecutableName("dotnet zeroql")
    .AddCommand(ConfigInitCommand.Descriptor)
    .AddCommand(ConfigEchoOutputCommand.Descriptor)
    .AddCommand(GenerateCommand.Descriptor)
    .AddCommand(ExtractQueriesCommand.Descriptor)
    .AddCommand(PullSchemaCommand.Descriptor)
    .Build()
    .RunAsync();
