import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface DocumentResponse {
  id: string;
  fileName: string;
  uploadedAtUtc: string;
}

export interface RetrievedChunk {
  chunkIndex: number;
  content: string;
  similarityScore: number;
}

export interface AskQuestionResponse {
  answer: string;
  sources: RetrievedChunk[];
}

@Injectable({
  providedIn: 'root'
})
export class DocumentService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/Documents`;

  uploadDocument(file: File): Observable<DocumentResponse> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<DocumentResponse>(
      `${this.apiUrl}/upload`,
      formData
    );
  }

  getDocuments(): Observable<DocumentResponse[]> {
    return this.http.get<DocumentResponse[]>(this.apiUrl);
  }

  getDocumentById(id: string): Observable<DocumentResponse> {
    return this.http.get<DocumentResponse>(`${this.apiUrl}/${id}`);
  }

  generateSummary(id: string): Observable<{ summary: string }> {
    return this.http.post<{ summary: string }>(
        `${this.apiUrl}/${id}/summary`,
        {}
    );
    }

    askQuestion(
        id: string,
        question: string
        ): Observable<AskQuestionResponse> {
        return this.http.post<AskQuestionResponse>(
            `${this.apiUrl}/${id}/ask`,
            { question }
        );
    }

    indexDocument(id: string): Observable<{ message: string; chunksCreated: number }> {
    return this.http.post<{ message: string; chunksCreated: number }>(
        `${this.apiUrl}/${id}/index`,
        {}
    );
    }
    
}