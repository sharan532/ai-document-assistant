using AIDocumentAssistant.Application.DTOs;
using AIDocumentAssistant.Application.Interfaces;
using AIDocumentAssistant.Domain.Entities;

namespace AIDocumentAssistant.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IAiService _aiService;
    private readonly IDocumentSearchService _documentSearchService;

    public DocumentService(IDocumentRepository documentRepository,IAiService aiService,
            IDocumentSearchService documentSearchService)
    {
        _documentRepository = documentRepository;
         _aiService = aiService;
         _documentSearchService = documentSearchService;
    }

    public async Task<DocumentResponseDto> UploadAsync(
        string fileName,
        string extractedText)
    {
        var document = new Document(fileName, extractedText);

        await _documentRepository.AddAsync(document);

        return new DocumentResponseDto
        {
            Id = document.Id,
            FileName = document.FileName,
            UploadedAtUtc = document.UploadedAtUtc,
            IndexingStatus = document.IndexingStatus
        };
    }

    public async Task<DocumentResponseDto?> GetByIdAsync(Guid id)
    {
        var document = await _documentRepository.GetByIdAsync(id);

        if (document == null)
            return null;

        return new DocumentResponseDto
        {
            Id = document.Id,
            FileName = document.FileName,
            UploadedAtUtc = document.UploadedAtUtc,
            IndexingStatus = document.IndexingStatus
        };
    }

    public async Task<List<DocumentResponseDto>> GetAllAsync()
    {
        var documents = await _documentRepository.GetAllAsync();

        return documents.Select(document => new DocumentResponseDto
        {
            Id = document.Id,
            FileName = document.FileName,
            UploadedAtUtc = document.UploadedAtUtc,
            IndexingStatus = document.IndexingStatus
        }).ToList();
    }

    public async Task<string?> GenerateSummaryAsync(Guid id)
    {
        var document = await _documentRepository.GetByIdAsync(id);

        if (document == null)
            return null;

        return await _aiService.GenerateSummaryAsync(
            document.ExtractedText);
    }

    
    public async Task<AskQuestionResponseDto?> AskQuestionAsync(
        Guid id,
        string question)
    {
        var document = await _documentRepository.GetByIdAsync(id);

        if (document == null)
            return null;

        var relevantChunks =
            await _documentSearchService.SearchRelevantChunksAsync(
                id,
                question,
                topK: 3);

        if (relevantChunks.Count == 0)
        {
            return new AskQuestionResponseDto
            {
                Answer = "No relevant information was found in this document."
            };
        }

        var context = string.Join(
            "\n\n",
            relevantChunks.Select(chunk => chunk.Content));

        var answer = await _aiService.AskQuestionAsync(context, question);

        return new AskQuestionResponseDto
        {
            Answer = answer,
            Sources = relevantChunks
        };
    }

}