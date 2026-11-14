using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIDocumentAssistant.Domain.Entities;

namespace AIDocumentAssistant.Application.Interfaces
{
    public interface IDocumentChunkSearchRepository
    {
        Task<List<DocumentChunk>> GetByDocumentIdAsync(Guid documentId);
    }
}