import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ClaimService } from '../../services/claim.service';
import { ClaimDto } from '../../api/api-types';

@Component({
  standalone: true,
  selector: 'app-claims-queue',
  imports: [CommonModule, RouterLink],
  template: `
  <section>
    <div class="page-header"><h2>Claims Triage</h2></div>
    <div class="filters segmented">
      <span>Status:</span>
      <button class="btn" [class.active]="status===null" (click)="set(null)">Any</button>
      <button class="btn" [class.active]="status==='New'" (click)="set('New')">New</button>
      <button class="btn" [class.active]="status==='InReview'" (click)="set('InReview')">In Review</button>
      <button class="btn" [class.active]="status==='InfoRequested'" (click)="set('InfoRequested')">Info Requested</button>
      <button class="btn" [class.active]="status==='Approved'" (click)="set('Approved')">Approved</button>
      <button class="btn" [class.active]="status==='Rejected'" (click)="set('Rejected')">Rejected</button>
      <button class="btn" [class.active]="status==='Closed'" (click)="set('Closed')">Closed</button>
    </div>
    <div class="card"><div class="card-body">
    <table class="table">
      <thead>
        <tr>
          <th>#</th><th>Title</th><th>Status</th><th>Priority</th><th>Type</th><th>Amount</th><th>Assigned</th><th></th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let c of claims">
          <td>{{ c.claimNumber }}</td>
          <td>{{ c.title }}</td>
          <td><span class="badge" [ngClass]="statusClass(c.status)">{{ c.status }}</span></td>
          <td>{{ c.priority }}</td>
          <td>{{ c.type }}</td>
          <td>{{ c.amount | currency }}</td>
          <td>{{ c.assignedTo || '-' }}</td>
          <td><a [routerLink]="['/claims', c.id]">Open</a></td>
        </tr>
        <tr *ngIf="!claims.length"><td colspan="8">No claims found.</td></tr>
      </tbody>
    </table>
    </div></div>
  </section>
  `,
  styles: [`.filters{margin:10px 0;display:flex;gap:6px;align-items:center}.btn{padding:4px 8px}.btn.active{background:#444;color:#fff}`]
})
export class ClaimsQueueComponent implements OnInit {
  status: string | null = 'New';
  claims: ClaimDto[] = [];
  loading = false;
  constructor(private claimsSvc: ClaimService) {}
  ngOnInit(){ this.load(); }
  set(s: string | null){ this.status = s; this.load(); }
  load(){
    this.loading = true;
    const src = this.status ? this.claimsSvc.getClaimsByStatus(this.status) : this.claimsSvc.getAllClaims();
    src.subscribe(r => { this.claims = r; this.loading=false; });
  }
  statusClass(s: any){
    const k = (String(s)||'').toLowerCase();
    if(k==='submitted') return 'status-submitted';
    return `status-${k}`;
  }
}
