using System.Diagnostics;
using HelloWorldMcp.Tools;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Two transports are supported:
//   MCP_TRANSPORT=http -> Streamable HTTP server at /mcp (launched by VS Code for debugging).
//   anything else      -> stdio server (OpenCode/other MCP clients launch this process).
var useHttp = string.Equals(
    Environment.GetEnvironmentVariable("MCP_TRANSPORT"),
    "http",
    StringComparison.OrdinalIgnoreCase);

if (useHttp)
{
    // Streamable HTTP mode. Start this from VS Code with the
    // "Launch HelloWorldMcp (HTTP)" configuration; OpenCode connects to
    // http://127.0.0.1:5199/mcp (see opencode.json) - no debugger attach needed.
    var webBuilder = WebApplication.CreateBuilder(args);

    // Used by PoemTools (the find_poem tool) to call the poem search API. Registering it
    // in DI lets the MCP SDK inject it as a tool-method parameter automatically.
    webBuilder.Services.AddSingleton(new HttpClient
    {
        BaseAddress = new Uri("https://pq.adicon.ir/"),
        Timeout = TimeSpan.FromSeconds(20),
    });

    webBuilder.Services
        .AddMcpServer()
        .WithHttpTransport()
        .WithToolsFromAssembly();

    var app = webBuilder.Build();
    app.MapMcp("/mcp");
    await app.RunAsync();
    return;
}

// Stdio MCP server: the client launches this process and talks to it over
// stdin/stdout using JSON-RPC. Logs MUST go to stderr so they don't corrupt
// the JSON-RPC stream on stdout.

// Optional stdio debugging aid: when OpenCode starts this server with
// MCP_WAIT_FOR_DEBUGGER=1, pause here until a debugger is attached from VS Code.
if (Environment.GetEnvironmentVariable("MCP_WAIT_FOR_DEBUGGER") == "1")
{
    Console.Error.WriteLine(
        $"[HelloWorldMcp] Waiting for debugger to attach... PID: {Environment.ProcessId} " +
        "(VS Code: Run and Debug -> 'Attach to HelloWorldMcp')");

    var deadline = DateTime.UtcNow.AddSeconds(180);
    while (!Debugger.IsAttached && DateTime.UtcNow < deadline)
    {
        Thread.Sleep(100);
    }

    Console.Error.WriteLine(Debugger.IsAttached
        ? "[HelloWorldMcp] Debugger attached. Starting MCP server..."
        : "[HelloWorldMcp] No debugger attached within 180 seconds. Starting MCP server anyway...");
}

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Used by PoemTools (the find_poem tool) to call the poem search API. Registering it
// in DI lets the MCP SDK inject it as a tool-method parameter automatically.
builder.Services.AddSingleton(new HttpClient
{
    BaseAddress = new Uri("https://pq.adicon.ir/"),
    Timeout = TimeSpan.FromSeconds(20),
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
