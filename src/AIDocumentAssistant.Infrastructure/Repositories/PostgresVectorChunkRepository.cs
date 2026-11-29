
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.DTOs;
using AIDocumentAssistant.Application.Interfaces;
using AIDocumentAssistant.Infrastructure.Data;
using AIDocumentAssistant.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace AIDocumentAssistant.Infrastructure.Repositories;

public class PostgresVectorChunkRepository : IVectorChunkRepository
{
    private readonly VectorDbContext _context;

    private const int RrfK = 60;

    public PostgresVectorChunkRepository(VectorDbContext context)
    {
        _context = context;
    }

    public async Task ReplaceForDocumentAsync(
        Guid documentId,
        List<AIDocumentAssistant.Domain.Entities.DocumentChunk> chunks)
    {
        var newChunks = new List<VectorDocumentChunk>();

        foreach (var chunk in chunks)
        {
            var embedding = JsonSerializer.Deserialize<float[]>(
                chunk.EmbeddingJson);

            if (embedding == null || embedding.Length != 768)
            {
                throw new InvalidOperationException(
                    $"Invalid embedding dimensions for chunk {chunk.Id}.");
            }

            newChunks.Add(new VectorDocumentChunk
            {
                Id = chunk.Id,
                DocumentId = documentId,
                Content = chunk.Content,
                ChunkIndex = chunk.ChunkIndex,
                Embedding = new Vector(embedding)
            });
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        await _context.DocumentChunks
            .Where(x => x.DocumentId == documentId)
            .ExecuteDeleteAsync();

        await _context.DocumentChunks.AddRangeAsync(newChunks);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
    }

    public async Task<List<RetrievedChunkDto>> SearchSimilarAsync(
        Guid documentId,
        float[] queryEmbedding,
        string question,
        int topK = 3)
    {
        if (queryEmbedding == null || queryEmbedding.Length != 768)
        {
            throw new InvalidOperationException(
                "Query embedding must contain 768 dimensions.");
        }

        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException(
                "Question cannot be empty.",
                nameof(question));
        }

        var candidateCount = Math.Max(topK * 5, 20);
        var vector = new Vector(queryEmbedding);

        // 1. Vector search
        var vectorResults = await _context.DocumentChunks
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId)
            .OrderBy(x => x.Embedding.CosineDistance(vector))
            .Take(candidateCount)
            .ToListAsync();

        // 2. Keyword search
        var keywordResults = await _context.DocumentChunks
            .FromSqlInterpolated($@"
                SELECT ""Id"",
                       ""DocumentId"",
                       ""Content"",
                       ""Embedding"",
                       ""ChunkIndex""
                FROM ""DocumentChunks""
                WHERE ""DocumentId"" = {documentId}
                  AND to_tsvector('english', ""Content"")
                      @@ websearch_to_tsquery('english', {question})
                ORDER BY ts_rank_cd(
                    to_tsvector('english', ""Content""),
                    websearch_to_tsquery('english', {question})
                ) DESC
                LIMIT {candidateCount}")
            .AsNoTracking()
            .ToListAsync();

        // 3. Reciprocal Rank Fusion
        var rrfScores = new Dictionary<Guid, double>();
        var chunksById = new Dictionary<Guid, VectorDocumentChunk>();

        // Add vector-search rankings
        for (var i = 0; i < vectorResults.Count; i++)
        {
            var chunk = vectorResults[i];
            var rank = i + 1;

            rrfScores[chunk.Id] =
                rrfScores.GetValueOrDefault(chunk.Id) +
                (1.0 / (RrfK + rank));

            chunksById[chunk.Id] = chunk;
        }

        // Add keyword-search rankings
        for (var i = 0; i < keywordResults.Count; i++)
        {
            var chunk = keywordResults[i];
            var rank = i + 1;

            rrfScores[chunk.Id] =
                rrfScores.GetValueOrDefault(chunk.Id) +
                (1.0 / (RrfK + rank));

            chunksById[chunk.Id] = chunk;
        }

        // 4. Return the highest-ranked chunks
        return rrfScores
            .OrderByDescending(x => x.Value)
            .Take(Math.Max(1, topK))
            .Select(x => new RetrievedChunkDto
            {
                ChunkIndex = chunksById[x.Key].ChunkIndex,
                Content = chunksById[x.Key].Content,
                SimilarityScore = x.Value
            })
            .ToList();
    }
}
