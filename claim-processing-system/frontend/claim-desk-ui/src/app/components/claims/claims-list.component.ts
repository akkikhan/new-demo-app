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
  <div class="container">
    <h2>My Claims</h2>
    <div class="new-claim">
      <h3>Create Draft</h3>
      <form (ngSubmit)="create()">
        <input [(ngModel)]="createModel.title" name="title" placeholder="Title" required />
        <input [(ngModel)]="createModel.description" name="description" placeholder="Description" />
        <select [(ngModel)]="createModel.type" name="type">
          <option>Medical</option>
          <option>Dental</option>
          <option>Vision</option>
          <option>Prescription</option>
          <option>Other</option>
        </select>
        <select [(ngModel)]="createModel.priority" name="priority">
          <option>Low</option>
          <option>Medium</option>
          <option>High</option>
          <option>Critical</option>
        </select>
        <input [(ngModel)]="createModel.amount" name="amount" type="number" step="0.01" placeholder="Amount" />
        <button type="submit">Create Draft</button>
      </form>
    </div>

    <table>
      <thead>
        <tr>
          <th>#</th><th>Title</th><th>Status</th><th>Amount</th><th></th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let c of claims">
          <td>{{ c.claimNumber }}</td>
          <td>{{ c.title }}</td>
          <td>{{ c.status }}</td>
          <td>{{ c.amount | currency }}</td>
          <td>
            <a [routerLink]="['/claims', c.id]">Open</a>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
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
}

