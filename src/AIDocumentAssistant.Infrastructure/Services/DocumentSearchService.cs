
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.DTOs;
using AIDocumentAssistant.Application.Interfaces;

namespace AIDocumentAssistant.Infrastructure.Services;

public class DocumentSearchService : IDocumentSearchService
{
    private readonly IVectorChunkRepository _chunkRepository;
    private readonly IEmbeddingService _embeddingService;

    public DocumentSearchService(
        IVectorChunkRepository chunkRepository,
        IEmbeddingService embeddingService)
    {
        _chunkRepository = chunkRepository;
        _embeddingService = embeddingService;
    }

    public async Task<List<RetrievedChunkDto>> SearchRelevantChunksAsync(
        Guid documentId,
        string question,
        int topK = 3)
    {
        var questionEmbedding =
            await _embeddingService.GenerateEmbeddingAsync(
                question,
                "RETRIEVAL_QUERY");

        return await _chunkRepository.SearchSimilarAsync(
            documentId,
            questionEmbedding,
            question,
            topK);
    }
}
