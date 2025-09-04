import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ClaimService } from '../../services/claim.service';
import { ClaimDto, CreateClaimDto } from '../../api/api-types';

@Component({
  standalone: true,
  selector: 'app-claims-list',
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
  <section>
    <div class="page-header"><h2>My Claims</h2></div>
    <div class="card"><div class="card-body">
      <form (ngSubmit)="create()" style="display:flex; gap:8px; flex-wrap:wrap; align-items:center">
        <input [(ngModel)]="createModel.title" name="title" class="form-control" placeholder="Title" required style="max-width:220px"/>
        <input [(ngModel)]="createModel.description" name="description" class="form-control" placeholder="Description" style="flex:1;min-width:220px"/>
        <select [(ngModel)]="createModel.type" name="type" class="form-control" style="max-width:160px">
          <option>Medical</option><option>Dental</option><option>Vision</option><option>Prescription</option><option>Other</option>
        </select>
        <select [(ngModel)]="createModel.priority" name="priority" class="form-control" style="max-width:140px">
          <option>Low</option><option>Medium</option><option>High</option><option>Critical</option>
        </select>
        <input [(ngModel)]="createModel.amount" name="amount" class="form-control" type="number" step="0.01" placeholder="Amount" style="max-width:140px"/>
        <button type="submit" class="btn btn-primary">Create Draft</button>
      </form>
    </div></div>

    <div class="card" style="margin-top:16px"><div class="card-body">
      <table class="table">
        <thead>
          <tr>
            <th>#</th><th>Title</th><th>Status</th><th>Amount</th><th></th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let c of claims">
            <td>{{ c.claimNumber }}</td>
            <td>{{ c.title }}</td>
            <td><span class="badge" [ngClass]="statusClass(c.status)">{{ c.status }}</span></td>
            <td>{{ c.amount | currency }}</td>
            <td>
              <a class="btn btn-secondary" [routerLink]="['/claims', c.id]">Open</a>
            </td>
          </tr>
          <tr *ngIf="!claims.length"><td colspan="5">No claims yet.</td></tr>
        </tbody>
      </table>
    </div></div>
  </section>
  `
})
export class ClaimsListComponent implements OnInit {
  claims: ClaimDto[] = [];
  createModel: CreateClaimDto = { title: '', description: '', type: 'Other', priority: 'Medium', amount: 0 };

  constructor(private claimsSvc: ClaimService) {}

  ngOnInit() { this.load(); }

  load() {
    this.claimsSvc.getMyClaims().subscribe(res => this.claims = res);
  }

  create() {
    this.claimsSvc.createClaim(this.createModel).subscribe(() => this.load());
  }

  statusClass(s: any){
    const k = (String(s)||'').toLowerCase();
    if(k==='submitted') return 'status-submitted';
    return `status-${k}`;
  }
}
