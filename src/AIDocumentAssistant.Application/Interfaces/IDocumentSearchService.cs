using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.DTOs;

namespace AIDocumentAssistant.Application.Interfaces
{
    public interface IDocumentSearchService
    {
        Task<List<RetrievedChunkDto>> SearchRelevantChunksAsync(
        Guid documentId,
        string question,
        int topK = 3);
    }
}