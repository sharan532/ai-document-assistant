using System.Net.Http.Json;
using System.Text.Json;
using AIDocumentAssistant.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AIDocumentAssistant.Infrastructure.Services;

public class GeminiAiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiAiService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> GenerateSummaryAsync(string documentText)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        var model = _configuration["Gemini:Model"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Gemini API key is not configured.");

        if (string.IsNullOrWhiteSpace(model))
            throw new InvalidOperationException("Gemini model is not configured.");

        if (string.IsNullOrWhiteSpace(documentText))
            throw new ArgumentException("Document text cannot be empty.");

        // Limit input size for this initial version.
        var textToSummarize = documentText.Length > 20000
            ? documentText[..20000]
            : documentText;

        var request = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = $"Summarize this document. Include the main points, important details and conclusions. Use clear headings and bullet points.\n\n{textToSummarize}"
                        }
                    }
                }
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        using var response = await _httpClient.PostAsJsonAsync(url, request);

        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini API returned {(int)response.StatusCode}: {responseBody}");
        }

        using var json = JsonDocument.Parse(responseBody);

        var summary = json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return summary ?? "Gemini did not return a summary.";
    }

    public async Task<string> AskQuestionAsync(string documentText, string question)
    {
        if (string.IsNullOrWhiteSpace(documentText))
            throw new ArgumentException("Document text cannot be empty.");

        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.");

        var prompt = $"""
            You are an AI document assistant.

            Answer the user's question using ONLY the provided document context.

            If the answer is not available in the context, clearly say:
            "I couldn't find this information in the uploaded document."

            Do not invent facts or use outside knowledge.

            DOCUMENT CONTEXT:
            {documentText}

            USER QUESTION:
            {question}
            """;

        var apiKey = _configuration["Gemini:ApiKey"];
        var model = _configuration["Gemini:Model"];

        var request = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        using var response = await _httpClient.PostAsJsonAsync(url, request);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Gemini API returned {(int)response.StatusCode}: {responseBody}");

        using var json = JsonDocument.Parse(responseBody);

        return json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "No answer returned.";
    }
}