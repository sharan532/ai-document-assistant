
using AIDocumentAssistant.Application.DTOs;
using AIDocumentAssistant.Domain.Entities;

namespace AIDocumentAssistant.Application.Interfaces;

public interface IVectorChunkRepository
{
    Task ReplaceForDocumentAsync(
        Guid documentId,
        List<DocumentChunk> chunks);

    Task<List<RetrievedChunkDto>> SearchSimilarAsync(
        Guid documentId,
        float[] queryEmbedding,
        string question,
        int topK = 3);
}
