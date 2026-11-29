using Pgvector;

namespace AIDocumentAssistant.Infrastructure.Persistence.Entities;

public class VectorDocumentChunk
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public string Content { get; set; } = string.Empty;

    public Vector Embedding { get; set; } = null!;

    public int ChunkIndex { get; set; }
}