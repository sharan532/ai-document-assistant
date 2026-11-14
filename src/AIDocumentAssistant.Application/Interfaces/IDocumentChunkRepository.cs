using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIDocumentAssistant.Domain.Entities;

namespace AIDocumentAssistant.Application.Interfaces
{
    public interface IDocumentChunkRepository
    {
        Task ReplaceForDocumentAsync(
        Guid documentId,
        List<DocumentChunk> chunks);
    }
}