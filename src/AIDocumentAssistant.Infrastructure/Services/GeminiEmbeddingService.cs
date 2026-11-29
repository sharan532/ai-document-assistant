using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AIDocumentAssistant.Infrastructure.Services
{
    public class GeminiEmbeddingService: IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiEmbeddingService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        string taskType)
    {
        var apiKey = _configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API key is missing.");

        var model = _configuration["Gemini:EmbeddingModel"]
            ?? "gemini-embedding-001";

        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:embedContent?key={Uri.EscapeDataString(apiKey)}";

        var requestBody = new
        {
            content = new
            {
                parts = new[]
                {
                    new { text }
                }
            },
            taskType,
            outputDimensionality = 768
        };

        using var response = await _httpClient.PostAsJsonAsync(
            url,
            requestBody);

        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini embedding failed: {responseBody}");
        }

        using var json = JsonDocument.Parse(responseBody);

        var values = json.RootElement
            .GetProperty("embedding")
            .GetProperty("values");

        return values
            .EnumerateArray()
            .Select(value => value.GetSingle())
            .ToArray();
    }
}
}