using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDocumentAssistant.Application.Interfaces
{
    public interface IAiService
    {
        Task<string> GenerateSummaryAsync(string documentText);
        Task<string> AskQuestionAsync(string documentText, string question);
    }
}