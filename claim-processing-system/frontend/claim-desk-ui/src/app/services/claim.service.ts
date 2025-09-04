import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ClaimDto, CreateClaimDto, UpdateClaimDto, ClaimDetailDto } from '../api/api-types';

@Injectable({
  providedIn: 'root'
})
export class ClaimService {
  private apiUrl = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  getAllClaims(): Observable<ClaimDto[]> {
    return this.http.get<any>(`${this.apiUrl}/claims`).pipe(
      map(r => (r?.items ?? r) as ClaimDto[])
    );
  }

  getClaimsByStatus(status: string): Observable<ClaimDto[]> {
    return this.http.get<any>(`${this.apiUrl}/claims`, { params: { status } }).pipe(
      map(r => (r?.items ?? r) as ClaimDto[])
    );
  }

  getClaimById(id: string): Observable<ClaimDetailDto> {
    return this.http.get<ClaimDetailDto>(`${this.apiUrl}/claims/${id}`);
  }

  getMyClaims(): Observable<ClaimDto[]> {
    return this.http.get<ClaimDto[]>(`${this.apiUrl}/claims/my-claims`);
  }

  createClaim(claim: CreateClaimDto): Observable<ClaimDto> {
    return this.http.post<ClaimDto>(`${this.apiUrl}/claims`, claim);
  }

  updateClaim(id: string, claim: UpdateClaimDto): Observable<ClaimDto> {
    return this.http.put<ClaimDto>(`${this.apiUrl}/claims/${id}`, claim);
  }

  submitClaim(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/claims/${id}/submit`, {});
  }

  updateStatus(id: string, body: any): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/claims/${id}/status`, body);
  }

  getHistory(id: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/claims/${id}/history`);
  }

  deleteClaim(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/claims/${id}`);
  }

  addComment(claimId: string, comment: string, isInternal?: boolean): Observable<any> {
    return this.http.post(`${this.apiUrl}/claims/${claimId}/comments`, { comment, isInternal: !!isInternal });
  }

  uploadDocument(claimId: string, file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post(`${this.apiUrl}/claims/${claimId}/documents`, formData);
  }
}
