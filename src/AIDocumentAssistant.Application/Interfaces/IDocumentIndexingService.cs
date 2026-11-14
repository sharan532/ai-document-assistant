using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDocumentAssistant.Application.Interfaces
{
    public interface IDocumentIndexingService
    {
        Task<int> IndexDocumentAsync(Guid documentId);
    }
}