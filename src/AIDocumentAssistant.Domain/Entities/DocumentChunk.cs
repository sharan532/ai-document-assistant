using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDocumentAssistant.Domain.Entities
{
    public class DocumentChunk
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid DocumentId { get; private set; }

        public string Content { get; private set; } = string.Empty;

        public string EmbeddingJson { get; private set; } = string.Empty;

        public int ChunkIndex { get; private set; }

        private DocumentChunk() { }

        public DocumentChunk(
            Guid documentId,
            string content,
            string embeddingJson,
            int chunkIndex)
        {
            DocumentId = documentId;
            Content = content;
            EmbeddingJson = embeddingJson;
            ChunkIndex = chunkIndex;
        }
    }
}