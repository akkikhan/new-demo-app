import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ClaimDto, CreateClaimDto, UpdateClaimDto, ClaimDetailDto } from '../api/api-types';

@Injectable({
  providedIn: 'root'
})
export class ClaimService {
  private apiUrl = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  getAllClaims(): Observable<ClaimDto[]> {
    return this.http.get<ClaimDto[]>(`${this.apiUrl}/claims`);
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

  deleteClaim(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/claims/${id}`);
  }

  addComment(claimId: string, comment: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/claims/${claimId}/comments`, { comment });
  }

  uploadDocument(claimId: string, file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post(`${this.apiUrl}/claims/${claimId}/documents`, formData);
  }
}
