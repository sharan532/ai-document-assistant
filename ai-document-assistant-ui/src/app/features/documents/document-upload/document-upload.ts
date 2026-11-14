import { Component, EventEmitter, inject, Output } from '@angular/core';
import { DocumentService } from '../../../core/services/document';

@Component({
  imports: [],
  selector: 'app-document-upload',
  styleUrl: './document-upload.scss',
  templateUrl: './document-upload.html',
})
export class DocumentUploadComponent {
  private documentService = inject(DocumentService);

  @Output() uploadCompleted = new EventEmitter<void>();

  selectedFile: File | null = null;
  message = '';
  isUploading = false;

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
    this.message = '';
  }

  upload(): void {
  if (!this.selectedFile) return;

  this.isUploading = true;

  this.documentService.uploadDocument(this.selectedFile)
    .subscribe({
      next: document => {
        console.log('Document uploaded:', document);

        // Automatically index the uploaded document.
        this.documentService.indexDocument(document.id)
          .subscribe({
            next: result => {
              console.log('Document indexed:', result);
              this.isUploading = false;
              this.uploadCompleted.emit();
            },
            error: error => {
              console.error('Indexing failed:', error);
              this.isUploading = false;
              alert(
                'Document uploaded, but indexing failed. Please retry indexing.'
              );
              this.uploadCompleted.emit();
            }
          });
      },
      error: error => {
        console.error('Upload failed:', error);
        this.isUploading = false;
      }
    });
}
}
