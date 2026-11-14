import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { AskQuestionResponse, DocumentResponse, DocumentService, RetrievedChunk } from '../../../core/services/document';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
@Component({
  imports: [DatePipe,
    FormsModule
  ],
  selector: 'app-document-list',
  styleUrl: './document-list.scss',
  templateUrl: './document-list.html',
})
export class DocumentListComponent implements OnInit {
  private documentService = inject(DocumentService);

  documents: DocumentResponse[] = [];
  isLoading = false;
  private cdr = inject(ChangeDetectorRef);
  summary = '';
  isGeneratingSummary = false;
  selectedDocumentId: string | null = null;
  question = '';
  answer = '';
  isAsking = false;
  sources: RetrievedChunk[] = [];

  selectDocument(id: string): void {
    this.selectedDocumentId = id;
    this.summary = '';
    this.answer = '';
    this.question = '';
  }
  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.isLoading = true;

    this.documentService.getDocuments().subscribe({
      next: (result) => {
        this.documents = result;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Failed to load documents:', error);
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  generateSummary(id: string): void {
  this.selectedDocumentId = id;
  this.summary = '';
  this.isGeneratingSummary = true;

  this.documentService.generateSummary(id).subscribe({
    next: (response) => {
      this.summary = response.summary;
      this.isGeneratingSummary = false;
      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error(error);
      this.isGeneratingSummary = false;
      this.cdr.detectChanges();
    }
  });
}

  askQuestion(): void {
    if (!this.selectedDocumentId || !this.question.trim()) {
      return;
    }

    this.isAsking = true;
    this.answer = '';

    this.documentService
      .askQuestion(this.selectedDocumentId, this.question)
      .subscribe({
        next: (response: AskQuestionResponse) => {
          console.log('AI Answer received:', response);

          this.answer = response.answer;
          this.sources = response.sources;
          this.isAsking = false;

          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Question API failed:', error);

          this.answer = 'Unable to get an answer. Please try again.';
          this.isAsking = false;

          this.cdr.detectChanges();
        }
      });
  }
}
