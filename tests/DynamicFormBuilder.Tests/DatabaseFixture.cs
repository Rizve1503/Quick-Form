using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DynamicFormBuilder.Tests;

public class DatabaseFixture : IAsyncLifetime
{
    public IConfiguration Configuration { get; }
    public string ProjectRoot { get; }

    public DatabaseFixture()
    {
    ProjectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        Configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(ProjectRoot, "src", "DynamicFormBuilder.Web", "appsettings.Development.json"))
            .Build();
    }

    public async Task InitializeAsync()
    {
        var scriptPath = Path.Combine(ProjectRoot, "database", "DynamicFormBuilder.sql");
        await RunSqlScriptAsync(scriptPath);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static async Task RunSqlScriptAsync(string scriptPath)
    {
        if (!File.Exists(scriptPath))
        {
            throw new FileNotFoundException("Database script was not found.", scriptPath);
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = "sqlcmd",
            Arguments = $"-S (localdb)\\MSSQLLocalDB -i \"{scriptPath}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Unable to start sqlcmd.");
        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"sqlcmd failed: {error}\n{output}");
        }
    }
}
