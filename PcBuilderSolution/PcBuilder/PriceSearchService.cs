using System.Text.Json;

namespace PcBuilder;

public record PriceResult(string Title, string Store, decimal? Price, string PriceText, string Link);

// Looks up product prices through SerpApi's Google Shopping API.
// Docs: https://serpapi.com/google-shopping-api
public class PriceSearchService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    public async Task<List<PriceResult>> SearchAsync(string query, AppSettings settings, CancellationToken ct = default)
    {
        var url = "https://serpapi.com/search.json?engine=google_shopping"
                  + $"&q={Uri.EscapeDataString(query)}"
                  + $"&gl={Uri.EscapeDataString(settings.CountryCode)}"
                  + "&hl=en"
                  + $"&api_key={Uri.EscapeDataString(settings.SerpApiKey)}";

        using var response = await Http.GetAsync(url, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        // SerpApi reports problems (bad key, no searches left, ...) in an "error" field.
        if (root.TryGetProperty("error", out var err))
            throw new InvalidOperationException(err.GetString());
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Server returned HTTP {(int)response.StatusCode}.");

        var results = new List<PriceResult>();
        if (!root.TryGetProperty("shopping_results", out var items) || items.ValueKind != JsonValueKind.Array)
            return results;

        foreach (var el in items.EnumerateArray())
        {
            decimal? price = null;
            if (el.TryGetProperty("extracted_price", out var p) &&
                p.ValueKind == JsonValueKind.Number && p.TryGetDecimal(out var d))
                price = d;

            var link = Str(el, "product_link");
            if (link.Length == 0) link = Str(el, "link");

            results.Add(new PriceResult(Str(el, "title"), Str(el, "source"), price, Str(el, "price"), link));
        }
        return results;
    }

    private static string Str(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
