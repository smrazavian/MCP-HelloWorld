using System.ComponentModel;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace HelloWorldMcp.Tools;

/// <summary>
/// Tools backed by the poem search API at https://pq.adicon.ir.
/// The <see cref="HttpClient"/> parameter is resolved from DI (see Program.cs) and
/// is therefore not exposed as an argument to the MCP client.
/// </summary>
[McpServerToolType]
public sealed class PoemTools
{
    private const int MaxLimit = 10;

    [McpServerTool(Name = "find_poem")]
    [Description("Finds Persian poems about a given topic using the pq.adicon.ir quotes API.")]
    public static async Task<string> FindPoem(
        HttpClient httpClient,
        [Description("Topic to search for, e.g. 'سلام' or 'عشق'.")] string topic,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topic))
        {
            throw new McpException("Topic must not be empty. Please provide a topic such as 'سلام' or 'عشق'.");
        }

        var normalizedTopic = topic.Trim();
        var limit = 1;

        var requestUri = $"api/quotes/search?q={Uri.EscapeDataString(normalizedTopic)}&limit={limit}";

        QuoteSearchResponse? response;
        try
        {
            response = await httpClient.GetFromJsonAsync<QuoteSearchResponse>(requestUri, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new McpException($"Calling the poem API failed: {ex.Message}");
        }
        catch (JsonException ex)
        {
            throw new McpException($"The poem API returned invalid JSON: {ex.Message}");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new McpException("Calling the poem API timed out.");
        }

        if (response is null || !response.Success)
        {
            throw new McpException("The poem API returned an unsuccessful response.");
        }

        if (response.Data is null || response.Data.Count == 0)
        {
            return $"شعری با این موضوع یافت نشد \"{normalizedTopic}\".";
        }

        var result = new StringBuilder();
        result.Append($"شعر درباره \"{normalizedTopic}\" ({response.Data.Count} به شرح زیر می باشد");
        if (response.Total is > 0)
        {
            result.Append($", {response.Total} کل تعداد");
        }
        result.AppendLine("):");

        for (var i = 0; i < response.Data.Count; i++)
        {
            var poem = response.Data[i];
            result.AppendLine();
            result.AppendLine($"{i + 1}. {poem.TextPersian?.Trim()}");

            var details = new List<string>();
            if (!string.IsNullOrWhiteSpace(poem.Poet)) details.Add($"شعر: {poem.Poet}");
            if (!string.IsNullOrWhiteSpace(poem.Title)) details.Add($"عنوان: {poem.Title}");
            if (!string.IsNullOrWhiteSpace(poem.Book)) details.Add($"کتاب: {poem.Book}");
            else if (!string.IsNullOrWhiteSpace(poem.Source)) details.Add($"منبع: {poem.Source}");
            if (!string.IsNullOrWhiteSpace(poem.Category)) details.Add($"دسته بندی: {poem.Category}");

            if (details.Count > 0)
            {
                result.AppendLine("   " + string.Join(" | ", details));
            }
        }

        return result.ToString().TrimEnd();
    }

    private sealed record QuoteSearchResponse(
        [property: JsonPropertyName("success")] bool Success,
        [property: JsonPropertyName("data")] List<QuoteItem>? Data,
        [property: JsonPropertyName("total")] int? Total);

    // The API returns slightly different fields depending on the item's "kind"
    // (poetry, shereno, ...), so everything except the text is optional.
    private sealed record QuoteItem(
        [property: JsonPropertyName("text_persian")] string? TextPersian,
        [property: JsonPropertyName("poet")] string? Poet,
        [property: JsonPropertyName("title")] string? Title,
        [property: JsonPropertyName("book")] string? Book,
        [property: JsonPropertyName("source")] string? Source,
        [property: JsonPropertyName("category")] string? Category);
}
