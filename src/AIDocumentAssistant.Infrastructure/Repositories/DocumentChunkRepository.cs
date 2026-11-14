using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIDocumentAssistant.Application.Interfaces;
using AIDocumentAssistant.Domain.Entities;
using AIDocumentAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AIDocumentAssistant.Infrastructure.Repositories
{
    public class DocumentChunkRepository : IDocumentChunkRepository, IDocumentChunkSearchRepository
    {
        private readonly AppDbContext _context;

        public DocumentChunkRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task ReplaceForDocumentAsync(
            Guid documentId,
            List<DocumentChunk> chunks)
        {
            var existingChunks = await _context.DocumentChunks
                .Where(c => c.DocumentId == documentId)
                .ToListAsync();

            _context.DocumentChunks.RemoveRange(existingChunks);

            await _context.DocumentChunks.AddRangeAsync(chunks);

            await _context.SaveChangesAsync();
        }
        public async Task<List<DocumentChunk>> GetByDocumentIdAsync(
            Guid documentId)
        {
            return await _context.DocumentChunks
                .AsNoTracking()
                .Where(c => c.DocumentId == documentId)
                .ToListAsync();
        }
    }
}