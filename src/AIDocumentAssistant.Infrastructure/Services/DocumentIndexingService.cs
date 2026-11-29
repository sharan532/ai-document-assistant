using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.Interfaces;
using AIDocumentAssistant.Domain.Entities;

namespace AIDocumentAssistant.Infrastructure.Services
{
    public class DocumentIndexingService : IDocumentIndexingService
    {
        private readonly IDocumentRepository _documentRepository;
        // private readonly IDocumentChunkRepository _chunkRepository;
        private readonly IVectorChunkRepository _chunkRepository;
        private readonly IEmbeddingService _embeddingService;
        private readonly TextChunker _textChunker;

        public DocumentIndexingService(
            IDocumentRepository documentRepository,
            // IDocumentChunkRepository chunkRepository,
            IVectorChunkRepository chunkRepository,
            IEmbeddingService embeddingService,
            TextChunker textChunker)
        {
            _documentRepository = documentRepository;
            _chunkRepository = chunkRepository;
            _embeddingService = embeddingService;
            _textChunker = textChunker;
        }

        
    public async Task<int> IndexDocumentAsync(Guid documentId)
    {
        var document = await _documentRepository.GetByIdAsync(documentId);

        if (document == null)
            throw new KeyNotFoundException("Document not found.");

        // Mark indexing as pending.
        document.MarkIndexingPending();
        await _documentRepository.UpdateAsync(document);

        try
        {
            var textChunks = _textChunker.SplitText(document.ExtractedText);

            if (textChunks.Count == 0)
                throw new InvalidOperationException("No text available to index.");

            var documentChunks = new List<DocumentChunk>();

            for (int i = 0; i < textChunks.Count; i++)
            {
                var embedding = await _embeddingService.GenerateEmbeddingAsync(
                    textChunks[i],
                    "RETRIEVAL_DOCUMENT");

                var embeddingJson = JsonSerializer.Serialize(embedding);

                documentChunks.Add(new DocumentChunk(
                    documentId,
                    textChunks[i],
                    embeddingJson,
                    i));
            }

            await _chunkRepository.ReplaceForDocumentAsync(
                documentId,
                documentChunks);

            document.MarkAsIndexed();
            await _documentRepository.UpdateAsync(document);

            return documentChunks.Count;
        }
        catch
        {
            document.MarkIndexingFailed();
            await _documentRepository.UpdateAsync(document);
            throw;
        }
    }

    }
}