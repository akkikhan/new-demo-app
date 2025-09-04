import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ClaimDetailDto, ClaimStatus } from '../../api/api-types';
import { ClaimService } from '../../services/claim.service';
import { AuthService } from '../../services/auth.service';

@Component({
  standalone: true,
  selector: 'app-claim-detail',
  imports: [CommonModule, FormsModule],
  template: `
  <div *ngIf="claim">
    <h2>{{ claim.claimNumber }} - {{ claim.title }}</h2>
    <p>Status: {{ claim.status }}</p>

    <div *ngIf="claim.status === ClaimStatus.Draft">
      <button (click)="submit()">Submit</button>
    </div>

    <div class="transition" *ngIf="canTransition()">
      <h3>Update Status</h3>
      <select [(ngModel)]="statusUpdate.status" name="status">
        <option>InReview</option>
        <option>InfoRequested</option>
        <option>Approved</option>
        <option>Rejected</option>
        <option>Closed</option>
      </select>
      <input [(ngModel)]="statusUpdate.reasonCode" name="reason" placeholder="Reason code" />
      <input [(ngModel)]="statusUpdate.comment" name="comment" placeholder="Comment" />
      <label *ngIf="canInternal()"><input type="checkbox" [(ngModel)]="statusUpdate.isInternal" name="internal"/> Internal</label>
      <button (click)="updateStatus()">Apply</button>
    </div>

    <div class="comments">
      <h3>Comments</h3>
      <ul>
        <li *ngFor="let c of claim.comments">{{ c.createdAt | date:'short' }} - <strong *ngIf="c.isInternal">[Internal]</strong> {{ c.userName }}: {{ c.comment }}</li>
      </ul>
      <textarea [(ngModel)]="newComment" name="comment" placeholder="Add a comment"></textarea>
      <label *ngIf="canInternal()"><input type="checkbox" [(ngModel)]="newCommentInternal" name="commentInt"/> Internal</label>
      <button (click)="addComment()">Add</button>
    </div>

    <div class="history">
      <h3>Timeline</h3>
      <ul>
        <li *ngFor="let h of history">
          <span>{{ h.at | date:'short' }}</span>
          <span *ngIf="h.type==='status'">Status: {{ h.fromStatus }} -> {{ h.toStatus }} ({{ h.reasonCode }})</span>
          <span *ngIf="h.type==='comment'">Comment: <strong *ngIf="h.isInternal">[Internal]</strong> {{ h.comment }}</span>
          — {{ h.userName }}
        </li>
      </ul>
    </div>
  </div>
  `
})
export class ClaimDetailComponent implements OnInit {
  ClaimStatus = ClaimStatus;
  id!: string;
  claim?: ClaimDetailDto;
  history: any[] = [];
  statusUpdate: any = { status: 'InReview', reasonCode: '', comment: '', isInternal: true };
  newComment = '';
  newCommentInternal = false;

  constructor(private route: ActivatedRoute, private claims: ClaimService, private auth: AuthService) {}

  ngOnInit(): void {
    this.id = this.route.snapshot.params['id'];
    this.load();
  }

  load() {
    this.claims.getClaimById(this.id).subscribe(c => this.claim = c);
    this.claims.getHistory(this.id).subscribe(h => this.history = h);
  }

  submit() { this.claims.submitClaim(this.id).subscribe(() => this.load()); }
  updateStatus() { this.claims.updateStatus(this.id, this.statusUpdate).subscribe(() => this.load()); }
  addComment() {
    this.claims.addComment(this.id, this.newComment, this.newCommentInternal).subscribe(() => { this.newComment=''; this.newCommentInternal=false; this.load(); });
  }

  canTransition(): boolean {
    const roles = this.auth.getCurrentUser()?.roles || [];
    return roles.includes('Administrator') || roles.includes('Claims Adjuster');
  }
  canInternal(): boolean {
    return this.canTransition();
  }
}
