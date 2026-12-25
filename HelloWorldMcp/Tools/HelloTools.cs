using System.ComponentModel;
using ModelContextProtocol.Server;

namespace HelloWorldMcp.Tools;

/// <summary>
/// MCP tools exposed by this server. Every public method marked with
/// <see cref="McpServerToolAttribute"/> inside a class marked with
/// <see cref="McpServerToolTypeAttribute"/> is automatically discovered.
/// </summary>
[McpServerToolType]
public sealed class HelloTools
{
    [McpServerTool(Name = "hello")]
    [Description("Returns a friendly greeting for the given name.")]
    public static string Hello(
        [Description("Name of the person to greet. Defaults to 'World'.")] string name = "World")
    {
        return $"Hello, {name}!";
    }

    [McpServerTool(Name = "add")]
    [Description("Adds two numbers and returns the result.")]
    public static double Add(
        [Description("First number.")] double a,
        [Description("Second number.")] double b)
    {
        return a + b;
    }

    [McpServerTool(Name = "get_time")]
    [Description("Returns the current local date and time in ISO 8601 format.")]
    public static string GetTime()
    {
        return DateTimeOffset.Now.ToString("O");
    }
}
