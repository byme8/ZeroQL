using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace ZeroQL.Tests.Data;

public static class ProjectLoader
{
    private const string TargetFramework = "net11.0";

    private static readonly string Configuration = typeof(ProjectLoader).Assembly
        .GetCustomAttribute<AssemblyConfigurationAttribute>()!
        .Configuration;

    public static Project Load(string projectPath)
    {
        var fullPath = Path.GetFullPath(projectPath);
        var directory = Path.GetDirectoryName(fullPath)!;
        var name = Path.GetFileNameWithoutExtension(fullPath);

        var arguments = CSharpCommandLineParser.Default.Parse(
            GetCompilerArguments(fullPath),
            directory,
            sdkDirectory: null);

        if (arguments.Errors.Any())
        {
            throw new InvalidOperationException(
                $"Failed to parse compiler arguments of '{fullPath}':{Environment.NewLine}{string.Join(Environment.NewLine, arguments.Errors)}");
        }

        var projectId = ProjectId.CreateNewId(name);
        var documents = arguments.SourceFiles
            .Select(o => CreateDocument(projectId, o.Path))
            .ToArray();

        var references = arguments.MetadataReferences
            .Select(o => MetadataReference.CreateFromFile(o.Reference, o.Properties))
            .ToArray();

        var projectInfo = ProjectInfo.Create(
            projectId,
            VersionStamp.Create(),
            name,
            arguments.CompilationName ?? name,
            LanguageNames.CSharp,
            fullPath,
            compilationOptions: arguments.CompilationOptions,
            parseOptions: arguments.ParseOptions,
            documents: documents,
            metadataReferences: references);

        return new AdhocWorkspace().AddProject(projectInfo);
    }

    private static DocumentInfo CreateDocument(ProjectId projectId, string path)
    {
        using var stream = File.OpenRead(path);
        var text = TextAndVersion.Create(SourceText.From(stream), VersionStamp.Create(), path);

        return DocumentInfo.Create(
            DocumentId.CreateNewId(projectId, path),
            Path.GetFileName(path),
            loader: TextLoader.From(text),
            filePath: path);
    }

    private static string[] GetCompilerArguments(string projectPath)
    {
        RunDotnet("restore", projectPath);

        var output = RunDotnet(
            "msbuild",
            projectPath,
            "-target:Compile",
            $"-property:TargetFramework={TargetFramework}",
            $"-property:Configuration={Configuration}",
            "-property:DesignTimeBuild=true",
            "-property:BuildProjectReferences=false",
            "-property:SkipCompilerExecution=true",
            "-property:ProvideCommandLineArgs=true",
            "-property:NonExistentFile=__NonExistentSubDir__/__NonExistentFile__",
            "-getItem:CscCommandLineArgs");

        using var json = JsonDocument.Parse(output);
        return json.RootElement
            .GetProperty("Items")
            .GetProperty("CscCommandLineArgs")
            .EnumerateArray()
            .Select(o => o.GetProperty("Identity").GetString()!)
            .ToArray();
    }

    private static string RunDotnet(params string[] arguments)
    {
        var startInfo = new ProcessStartInfo("dotnet", arguments)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            Environment = { ["MSBUILDDISABLENODEREUSE"] = "1" },
        };

        using var process = Process.Start(startInfo)!;
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"'dotnet {string.Join(' ', arguments)}' failed with exit code {process.ExitCode}:{Environment.NewLine}{output}{error.Result}");
        }

        return output;
    }
}
