using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.DTOs;
using AIDocumentAssistant.Application.Interfaces;

namespace AIDocumentAssistant.Infrastructure.Services
{
    public class DocumentSearchService : IDocumentSearchService
    {
        private readonly IDocumentChunkSearchRepository _chunkRepository;
        private readonly IEmbeddingService _embeddingService;

        public DocumentSearchService(
            IDocumentChunkSearchRepository chunkRepository,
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
            var chunks = await _chunkRepository.GetByDocumentIdAsync(documentId);

            if (chunks.Count == 0)
                return new List<RetrievedChunkDto>();

            var questionEmbedding =
                await _embeddingService.GenerateEmbeddingAsync(
                    question,
                    "RETRIEVAL_QUERY");

            var results = chunks
                .Select(chunk =>
                {
                    var chunkEmbedding =
                        JsonSerializer.Deserialize<float[]>(chunk.EmbeddingJson);

                    if (chunkEmbedding == null ||
                        chunkEmbedding.Length != questionEmbedding.Length)
                    {
                        return null;
                    }

                    var score = CosineSimilarity(
                        questionEmbedding,
                        chunkEmbedding);

                    return new RetrievedChunkDto
                    {
                        ChunkIndex = chunk.ChunkIndex,
                        Content = chunk.Content,
                        SimilarityScore = score
                    };
                })
                .Where(x => x != null && x.SimilarityScore >= 0.35)
                .OrderByDescending(x => x!.SimilarityScore)
                .Take(Math.Max(1, topK))
                .Select(x => x!)
                .ToList();

            return results;
        }

        private static double CosineSimilarity(
            float[] vectorA,
            float[] vectorB)
        {
            double dotProduct = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                magnitudeA += vectorA[i] * vectorA[i];
                magnitudeB += vectorB[i] * vectorB[i];
            }

            if (magnitudeA == 0 || magnitudeB == 0)
                return 0;

            return dotProduct /
                (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
        }
    }
}