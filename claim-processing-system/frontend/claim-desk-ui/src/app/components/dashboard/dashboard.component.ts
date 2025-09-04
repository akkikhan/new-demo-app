import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ClaimService } from '../../services/claim.service';
import { ClaimDto, ClaimStatus, ClaimType, ClaimPriority, CreateClaimDto } from '../../api/api-types';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="dashboard">
      <header class="header">
        <h1>ClaimDesk Dashboard</h1>
        <div class="user-info">
          <span>Welcome, {{ currentUser?.name }}</span>
          <button (click)="logout()" class="btn btn-outline">Logout</button>
        </div>
      </header>

      <div class="main-content">
        <div class="actions-bar">
          <button (click)="showCreateForm = true" class="btn btn-primary">
            + Create New Claim
          </button>
          <button *ngIf="currentUser?.roles?.includes('Administrator')" (click)="goAdmin()" class="btn btn-secondary" style="margin-left:8px;">
            Admin Users
          </button>
          <div class="view-toggle">
            <button 
              (click)="changeViewMode('my')" 
              [class.active]="viewMode === 'my'"
              class="btn btn-secondary"
            >
              My Claims
            </button>
            <button 
              (click)="changeViewMode('all')" 
              [class.active]="viewMode === 'all'"
              class="btn btn-secondary"
            >
              All Claims
            </button>
            <ng-container *ngIf="viewMode==='all'">
              <span style="margin-left:12px;">Filter:</span>
              <button class="btn btn-secondary" [class.active]="statusFilter===null" (click)="setStatusFilter(null)">Any</button>
              <button class="btn btn-secondary" [class.active]="statusFilter==='New'" (click)="setStatusFilter('New')">New</button>
              <button class="btn btn-secondary" [class.active]="statusFilter==='InReview'" (click)="setStatusFilter('InReview')">In Review</button>
              <button class="btn btn-secondary" [class.active]="statusFilter==='InfoRequested'" (click)="setStatusFilter('InfoRequested')">Info Requested</button>
              <button class="btn btn-secondary" [class.active]="statusFilter==='Approved'" (click)="setStatusFilter('Approved')">Approved</button>
              <button class="btn btn-secondary" [class.active]="statusFilter==='Rejected'" (click)="setStatusFilter('Rejected')">Rejected</button>
              <button class="btn btn-secondary" [class.active]="statusFilter==='Closed'" (click)="setStatusFilter('Closed')">Closed</button>
            </ng-container>
          </div>
        </div>

        <!-- Create Claim Form -->
        <div *ngIf="showCreateForm" class="create-form-overlay">
          <div class="create-form">
            <h3>Create New Claim</h3>
            <form (ngSubmit)="createClaim()">
              <div class="form-group">
                <label>Title:</label>
                <input 
                  type="text" 
                  [(ngModel)]="newClaim.title" 
                  name="title"
                  required
                  class="form-control"
                  placeholder="Enter claim title"
                >
              </div>
              <div class="form-group">
                <label>Type:</label>
                <select 
                  [(ngModel)]="newClaim.type" 
                  name="type"
                  required
                  class="form-control"
                >
                  <option value="Medical">Medical</option>
                  <option value="Dental">Dental</option>
                  <option value="Vision">Vision</option>
                  <option value="Prescription">Prescription</option>
                  <option value="Other">Other</option>
                </select>
              </div>
              <div class="form-group">
                <label>Priority:</label>
                <select 
                  [(ngModel)]="newClaim.priority" 
                  name="priority"
                  required
                  class="form-control"
                >
                  <option value="Low">Low</option>
                  <option value="Medium">Medium</option>
                  <option value="High">High</option>
                  <option value="Critical">Critical</option>
                </select>
              </div>
              <div class="form-group">
                <label>Description:</label>
                <textarea 
                  [(ngModel)]="newClaim.description" 
                  name="description"
                  required
                  rows="3"
                  class="form-control"
                  placeholder="Enter claim description"
                ></textarea>
              </div>
              <div class="form-group">
                <label>Amount:</label>
                <input 
                  type="number" 
                  [(ngModel)]="newClaim.amount" 
                  name="amount"
                  required
                  step="0.01"
                  class="form-control"
                  placeholder="0.00"
                >
              </div>
              <div class="form-actions">
                <button type="submit" class="btn btn-primary">Create Claim</button>
                <button type="button" (click)="cancelCreate()" class="btn btn-secondary">Cancel</button>
              </div>
            </form>
          </div>
        </div>

        <!-- Claims List -->
        <div class="claims-section">
          <h2>{{ viewMode === 'my' ? 'My Claims' : 'All Claims' }}</h2>
          
          <div *ngIf="isLoading" class="loading">Loading claims...</div>
          
          <div *ngIf="!isLoading && claims.length === 0" class="no-claims">
            No claims found.
          </div>
          
          <div *ngIf="!isLoading && claims.length > 0" class="claims-grid">
            <div *ngFor="let claim of claims" class="claim-card">
              <div class="claim-header">
                <h4>{{ claim.claimNumber }}</h4>
                <span class="status-badge" [ngClass]="getStatusClass(claim.status)">
                  {{ getStatusText(claim.status) }}
                </span>
              </div>
              
              <div class="claim-body">
                <p><strong>Description:</strong> {{ claim.description }}</p>
                <p><strong>Amount:</strong> \${{ claim.amount | number:'1.2-2' }}</p>
                <p><strong>Submitted:</strong> {{ claim.createdAt | date:'short' }}</p>
                <p><strong>Submitted By:</strong> {{ claim.createdByEmail }}</p>
                <p *ngIf="claim.assignedTo"><strong>Assigned To:</strong> {{ claim.assignedTo }}</p>
              </div>
              
              <div class="claim-actions">
                <button (click)="viewClaim(claim)" class="btn btn-sm btn-primary">View Details</button>
                <button *ngIf="canEditClaim(claim)" (click)="editClaim(claim)" class="btn btn-sm btn-secondary">Edit</button>
              </div>
            </div>
          </div>
        </div>

        <div *ngIf="errorMessage" class="error-message">
          {{ errorMessage }}
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard {
      min-height: 100vh;
      background-color: #f8f9fa;
    }
    
    .header {
      background: white;
      padding: 1rem 2rem;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    
    .header h1 {
      margin: 0;
      color: #333;
    }
    
    .user-info {
      display: flex;
      align-items: center;
      gap: 1rem;
    }
    
    .main-content {
      padding: 2rem;
      max-width: 1200px;
      margin: 0 auto;
    }
    
    .actions-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 2rem;
    }
    
    .view-toggle {
      display: flex;
      gap: 0.5rem;
    }
    
    .btn {
      padding: 0.5rem 1rem;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      font-size: 0.9rem;
      transition: all 0.2s;
    }
    
    .btn-primary {
      background-color: #007bff;
      color: white;
    }
    
    .btn-primary:hover {
      background-color: #0056b3;
    }
    
    .btn-secondary {
      background-color: #6c757d;
      color: white;
    }
    
    .btn-secondary:hover {
      background-color: #545b62;
    }
    
    .btn-secondary.active {
      background-color: #495057;
    }
    
    .btn-outline {
      background-color: transparent;
      color: #007bff;
      border: 1px solid #007bff;
    }
    
    .btn-outline:hover {
      background-color: #007bff;
      color: white;
    }
    
    .btn-sm {
      padding: 0.25rem 0.5rem;
      font-size: 0.8rem;
    }
    
    .create-form-overlay {
      position: fixed;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background-color: rgba(0, 0, 0, 0.5);
      display: flex;
      justify-content: center;
      align-items: center;
      z-index: 1000;
    }
    
    .create-form {
      background: white;
      padding: 2rem;
      border-radius: 8px;
      width: 90%;
      max-width: 500px;
      box-shadow: 0 4px 20px rgba(0, 0, 0, 0.3);
    }
    
    .create-form h3 {
      margin-top: 0;
      margin-bottom: 1.5rem;
    }
    
    .form-group {
      margin-bottom: 1rem;
    }
    
    .form-group label {
      display: block;
      margin-bottom: 0.5rem;
      color: #333;
      font-weight: 500;
    }
    
    .form-control {
      width: 100%;
      padding: 0.5rem;
      border: 1px solid #ddd;
      border-radius: 4px;
      font-size: 1rem;
      box-sizing: border-box;
    }
    
    .form-control:focus {
      outline: none;
      border-color: #007bff;
      box-shadow: 0 0 0 2px rgba(0, 123, 255, 0.25);
    }
    
    .form-actions {
      display: flex;
      gap: 1rem;
      margin-top: 1.5rem;
    }
    
    .claims-section h2 {
      color: #333;
      margin-bottom: 1.5rem;
    }
    
    .loading {
      text-align: center;
      padding: 2rem;
      color: #666;
    }
    
    .no-claims {
      text-align: center;
      padding: 2rem;
      color: #666;
      background: white;
      border-radius: 8px;
    }
    
    .claims-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
      gap: 1.5rem;
    }
    
    .claim-card {
      background: white;
      border-radius: 8px;
      padding: 1.5rem;
      box-shadow: 0 2px 8px rgba(0,0,0,0.1);
      transition: transform 0.2s, box-shadow 0.2s;
    }
    
    .claim-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    }
    
    .claim-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1rem;
    }
    
    .claim-header h4 {
      margin: 0;
      color: #333;
    }
    
    .status-badge {
      padding: 0.25rem 0.75rem;
      border-radius: 12px;
      font-size: 0.8rem;
      font-weight: 500;
      text-transform: uppercase;
    }
    
    .status-submitted {
      background-color: #e7f3ff;
      color: #0066cc;
    }
    
    .status-under-review {
      background-color: #fff3cd;
      color: #856404;
    }
    
    .status-requires-info {
      background-color: #f8d7da;
      color: #721c24;
    }
    
    .status-approved {
      background-color: #d4edda;
      color: #155724;
    }
    
    .status-rejected {
      background-color: #f8d7da;
      color: #721c24;
    }
    
    .status-closed {
      background-color: #e2e3e5;
      color: #383d41;
    }
    
    .claim-body p {
      margin: 0.5rem 0;
      color: #666;
    }
    
    .claim-actions {
      display: flex;
      gap: 0.5rem;
      margin-top: 1rem;
      padding-top: 1rem;
      border-top: 1px solid #eee;
    }
    
    .error-message {
      color: #dc3545;
      text-align: center;
      margin-top: 1rem;
      padding: 0.75rem;
      background-color: #f8d7da;
      border: 1px solid #f5c6cb;
      border-radius: 4px;
    }
  `]
})
export class DashboardComponent implements OnInit {
  currentUser: any;
  claims: ClaimDto[] = [];
  viewMode: 'my' | 'all' = 'my';
  statusFilter: string | null = null;
  showCreateForm = false;
  isLoading = false;
  errorMessage = '';
  
  // Enum references for template
  ClaimType = ClaimType;
  ClaimPriority = ClaimPriority;
  
  newClaim: CreateClaimDto = {
    title: '',
    description: '',
    type: 'Other',
    priority: 'Medium',
    amount: 0
  };

  // Properties for claim details modal
  showClaimDetails = false;
  selectedClaim: ClaimDto | null = null;

  constructor(
    private authService: AuthService,
    private claimService: ClaimService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      if (!user) {
        this.router.navigate(['/login']);
      }
    });
    
    this.loadClaims();
  }

  loadClaims(): void {
    this.isLoading = true;
    this.errorMessage = '';
    
    let request: any;
    if (this.viewMode === 'my') {
      request = this.claimService.getMyClaims();
    } else {
      request = this.statusFilter ? this.claimService.getClaimsByStatus(this.statusFilter) : this.claimService.getAllClaims();
    }
    
    request.subscribe({
      next: (claims) => {
        this.claims = claims;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading claims:', error);
        this.errorMessage = 'Failed to load claims. Please try again.';
        this.isLoading = false;
      }
    });
  }

  createClaim(): void {
    if (this.newClaim.title && this.newClaim.description && this.newClaim.amount > 0) {
      this.claimService.createClaim(this.newClaim).subscribe({
        next: (claim) => {
          console.log('Claim created:', claim);
          this.showCreateForm = false;
          this.newClaim = {
            title: '',
            description: '',
            type: 'Other',
            priority: 'Medium',
            amount: 0
          };
          this.loadClaims();
        },
        error: (error) => {
          console.error('Error creating claim:', error);
          this.errorMessage = 'Failed to create claim. Please try again.';
        }
      });
    }
  }

  cancelCreate(): void {
    this.showCreateForm = false;
    this.newClaim = {
      title: '',
      description: '',
      type: 'Other',
      priority: 'Medium',
      amount: 0
    };
  }

  viewClaim(claim: ClaimDto): void {
    alert(`Claim Details:\n\nClaim Number: ${claim.claimNumber}\nTitle: ${claim.title}\nDescription: ${claim.description}\nType: ${claim.type}\nPriority: ${claim.priority}\nAmount: $${claim.amount}\nStatus: ${claim.status}\nSubmitted: ${claim.createdAt}\nSubmitted By: ${claim.createdByEmail}`);
  }

  editClaim(claim: ClaimDto): void {
    // For now, show edit form - in a real app this would open an edit modal
    alert(`Edit functionality coming soon!\n\nClaim: ${claim.title}\nStatus: ${claim.status}`);
  }

  canEditClaim(claim: ClaimDto): boolean {
    // User can edit their own claims if they're not closed/approved/rejected
    return claim.createdByEmail === this.currentUser?.email && 
           ![ClaimStatus.Approved, ClaimStatus.Rejected, ClaimStatus.Closed].includes(claim.status);
  }

  getStatusText(status: ClaimStatus): string {
    switch (status) {
      case ClaimStatus.Submitted: return 'Submitted';
      case ClaimStatus.UnderReview: return 'Under Review';
      case ClaimStatus.Pending: return 'Pending';
      case ClaimStatus.Approved: return 'Approved';
      case ClaimStatus.Rejected: return 'Rejected';
      case ClaimStatus.Closed: return 'Closed';
      default: return 'Unknown';
    }
  }

  getStatusClass(status: ClaimStatus): string {
    switch (status) {
      case ClaimStatus.Submitted: return 'status-submitted';
      case ClaimStatus.UnderReview: return 'status-under-review';
      case ClaimStatus.Pending: return 'status-pending';
      case ClaimStatus.Approved: return 'status-approved';
      case ClaimStatus.Rejected: return 'status-rejected';
      case ClaimStatus.Closed: return 'status-closed';
      default: return '';
    }
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  goAdmin(): void {
    this.router.navigate(['/admin/users']);
  }

  closeClaimDetails(): void {
    this.showClaimDetails = false;
    this.selectedClaim = null;
  }

  changeViewMode(mode: 'my' | 'all'): void {
    this.viewMode = mode;
    if (mode==='my') this.statusFilter = null;
    this.loadClaims();
  }

  setStatusFilter(status: string | null): void {
    this.statusFilter = status;
    this.loadClaims();
  }
}
