using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDocumentAssistant.Application.DTOs
{
    public class AskQuestionResponseDto
    {
        public string Answer { get; set; } = string.Empty;

        public List<RetrievedChunkDto> Sources { get; set; } = new();

    }
}