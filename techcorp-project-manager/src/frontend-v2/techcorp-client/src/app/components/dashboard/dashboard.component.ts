import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { RouterModule, Router } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { DashboardStats, Project, Task } from '../../models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatGridListModule,
    MatTableModule,
    MatChipsModule,
    RouterModule
  ],
  template: `
    <div class="dashboard-container">
      <div class="dashboard-header">
        <div class="header-content">
          <div class="welcome-section">
            <h1>Welcome back, {{currentUser?.firstName}}!</h1>
            <p class="subtitle">Here's what's happening with your projects</p>
          </div>
        </div>
        
        <!-- Quick Actions moved to top as separate section -->
        <div class="quick-actions-section" *ngIf="canCreateProjects">
          <div class="actions-header">
            <span class="actions-title">Quick Actions</span>
            <button mat-icon-button (click)="logout()" class="logout-btn" title="Logout">
              <mat-icon>logout</mat-icon>
            </button>
          </div>
          <div class="action-buttons">
            <button mat-raised-button color="primary" routerLink="/projects/new" class="action-btn primary">
              <mat-icon>add</mat-icon>
              New Project
            </button>
            <button mat-raised-button color="accent" routerLink="/tasks/new" class="action-btn secondary">
              <mat-icon>assignment_add</mat-icon>
              New Task
            </button>
            <button mat-raised-button routerLink="/users" *ngIf="isAdmin" class="action-btn tertiary">
              <mat-icon>people</mat-icon>
              Manage Users
            </button>
          </div>
        </div>
      </div>

      <!-- Statistics Cards -->
      <div class="stats-grid" *ngIf="stats">
        <mat-card class="stat-card projects">
          <mat-card-content>
            <div class="stat-content">
              <div class="stat-icon">
                <mat-icon>folder</mat-icon>
              </div>
              <div class="stat-details">
                <h3>{{stats.totalProjects}}</h3>
                <p>Total Projects</p>
                <span class="stat-sub">{{stats.activeProjects}} active</span>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="stat-card tasks">
          <mat-card-content>
            <div class="stat-content">
              <div class="stat-icon">
                <mat-icon>assignment</mat-icon>
              </div>
              <div class="stat-details">
                <h3>{{stats.totalTasks}}</h3>
                <p>Total Tasks</p>
                <span class="stat-sub">{{stats.completedTasks}} completed</span>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="stat-card users">
          <mat-card-content>
            <div class="stat-content">
              <div class="stat-icon">
                <mat-icon>people</mat-icon>
              </div>
              <div class="stat-details">
                <h3>{{stats.totalUsers}}</h3>
                <p>Team Members</p>
                <span class="stat-sub">{{stats.activeUsers}} active</span>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="stat-card overdue">
          <mat-card-content>
            <div class="stat-content">
              <div class="stat-icon">
                <mat-icon>schedule</mat-icon>
              </div>
              <div class="stat-details">
                <h3>{{stats.overdueTasks}}</h3>
                <p>Overdue Tasks</p>
                <span class="stat-sub">Need attention</span>
              </div>
            </div>
          </mat-card-content>
        </mat-card>
      </div>

      <!-- Content Grid -->
      <div class="content-grid">
        <!-- Recent Projects -->
        <mat-card class="content-card">
          <mat-card-header>
            <mat-card-title>Recent Projects</mat-card-title>
            <div class="spacer"></div>
            <button mat-button color="primary" routerLink="/projects">View All</button>
          </mat-card-header>
          <mat-card-content>
            <div class="project-list" *ngIf="stats?.recentProjects?.length; else noProjects">
              <div class="project-item" *ngFor="let project of (stats?.recentProjects || [])">
                <div class="project-info">
                  <h4>{{project.name}}</h4>
                  <p>{{project.description}}</p>
                </div>
                <div class="project-meta">
                  <mat-chip [class]="'status-' + project.status.toLowerCase()">
                    {{project.status}}
                  </mat-chip>
                  <span class="priority priority-{{project.priority.toLowerCase()}}">
                    {{project.priority}}
                  </span>
                </div>
              </div>
            </div>
            <ng-template #noProjects>
              <div class="empty-state">
                <mat-icon>folder_open</mat-icon>
                <p>No projects found</p>
              </div>
            </ng-template>
          </mat-card-content>
        </mat-card>

        <!-- Recent Tasks -->
        <mat-card class="content-card">
          <mat-card-header>
            <mat-card-title>Recent Tasks</mat-card-title>
            <div class="spacer"></div>
            <button mat-button color="primary" routerLink="/tasks">View All</button>
          </mat-card-header>
          <mat-card-content>
            <div class="task-list" *ngIf="stats?.recentTasks?.length; else noTasks">
              <div class="task-item" *ngFor="let task of (stats?.recentTasks || [])">
                <div class="task-info">
                  <h4>{{task.title}}</h4>
                  <p>{{task.description}}</p>
                </div>
                <div class="task-meta">
                  <mat-chip [class]="'status-' + task.status.toLowerCase().replace(' ', '-')">
                    {{task.status}}
                  </mat-chip>
                  <span class="due-date" *ngIf="task.dueDate">
                    Due: {{task.dueDate | date:'MMM d'}}
                  </span>
                </div>
              </div>
            </div>
            <ng-template #noTasks>
              <div class="empty-state">
                <mat-icon>assignment</mat-icon>
                <p>No tasks found</p>
              </div>
            </ng-template>
          </mat-card-content>
        </mat-card>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container {
      padding: 24px;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      min-height: 100vh;
    }

    .dashboard-header {
      margin-bottom: 24px;
      background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%);
      border-radius: 12px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      overflow: hidden;
      border: none;
    }

    .header-content {
      padding: 24px;
    }

    .welcome-section {
      margin-bottom: 0;
    }

    .dashboard-header h1 {
      margin: 0 0 8px 0;
      font-size: 28px;
      font-weight: 600;
      background: linear-gradient(135deg, #1f2937 0%, #374151 100%);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
    }

    .subtitle {
      margin: 0;
      color: #6b7280;
      font-size: 14px;
      font-weight: 500;
    }

    .quick-actions-section {
      padding: 20px 24px 24px;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      border-top: 1px solid #f3f4f6;
    }

    .actions-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 16px;
    }

    .actions-title {
      font-size: 14px;
      font-weight: 600;
      color: #374151;
    }

    .logout-btn {
      color: #ef4444;
      background: rgba(239, 68, 68, 0.1);
      border-radius: 8px;
      transition: all 0.2s ease;
    }

    .logout-btn:hover {
      background: rgba(239, 68, 68, 0.2);
      transform: translateY(-1px);
    }

    .action-buttons {
      display: flex;
      gap: 12px;
      flex-wrap: wrap;
      justify-content: flex-start;
    }

    .action-btn {
      display: flex;
      align-items: center;
      gap: 8px;
      padding: 10px 20px;
      border-radius: 8px;
      font-weight: 500;
      text-transform: none;
      font-size: 14px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.1);
      transition: all 0.2s ease;
      border: none;
    }

    .action-btn:hover {
      transform: translateY(-1px);
      box-shadow: 0 2px 4px rgba(0,0,0,0.15);
    }

    .action-btn.primary {
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      color: white;
    }

    .action-btn.secondary {
      background: linear-gradient(135deg, #ec4899 0%, #f97316 100%);
      color: white;
    }

    .action-btn.tertiary {
      background: linear-gradient(135deg, #06b6d4 0%, #3b82f6 100%);
      color: white;
    }

    .action-btn mat-icon {
      font-size: 18px;
      width: 18px;
      height: 18px;
    }

    .stats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
      gap: 20px;
      margin-bottom: 24px;
    }

    .stat-card {
      background: #ffffff;
      border-radius: 12px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      transition: all 0.3s ease;
      border: none;
      overflow: hidden;
    }

    .stat-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 6px rgba(0,0,0,0.1);
    }

    .stat-card mat-card-content {
      padding: 24px !important;
    }

    .stat-content {
      display: flex;
      align-items: center;
      gap: 16px;
    }

    .stat-icon {
      width: 56px;
      height: 56px;
      border-radius: 12px;
      display: flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }

    .projects .stat-icon {
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      color: white;
    }

    .tasks .stat-icon {
      background: linear-gradient(135deg, #ec4899 0%, #f97316 100%);
      color: white;
    }

    .users .stat-icon {
      background: linear-gradient(135deg, #06b6d4 0%, #3b82f6 100%);
      color: white;
    }

    .overdue .stat-icon {
      background: linear-gradient(135deg, #f59e0b 0%, #ef4444 100%);
      color: white;
    }

    .stat-icon mat-icon {
      font-size: 24px;
      width: 24px;
      height: 24px;
    }

    .stat-details {
      flex: 1;
    }

    .stat-details h3 {
      margin: 0 0 4px 0;
      font-size: 28px;
      font-weight: 700;
      color: #111827;
      line-height: 1;
    }

    .stat-details p {
      margin: 0 0 4px 0;
      font-size: 16px;
      color: #374151;
      font-weight: 600;
    }

    .stat-sub {
      font-size: 14px;
      color: #6b7280;
      font-weight: 500;
    }

    .content-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
      gap: 20px;
    }

    .content-card {
      background: #ffffff;
      border-radius: 12px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.05);
      border: none;
      overflow: hidden;
      transition: all 0.3s ease;
    }

    .content-card:hover {
      transform: translateY(-1px);
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }

    .content-card mat-card-header {
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      margin: -24px -24px 24px -24px;
      padding: 24px;
      border-bottom: none;
    }

    .content-card mat-card-title {
      font-size: 20px;
      font-weight: 700;
      color: #111827;
      margin: 0;
    }

    .content-card mat-card-content {
      padding: 24px !important;
    }

    .spacer {
      flex: 1;
    }

    .project-list, .task-list {
      display: flex;
      flex-direction: column;
      gap: 16px;
      margin: 0;
    }

    .project-item, .task-item {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      padding: 16px;
      border: none;
      border-radius: 8px;
      background: linear-gradient(135deg, #ffffff 0%, #fafbfc 100%);
      transition: all 0.2s ease;
      box-shadow: 0 1px 2px rgba(0,0,0,0.03);
      border: 1px solid #f3f4f6;
    }

    .project-item:hover, .task-item:hover {
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      box-shadow: 0 2px 4px rgba(0,0,0,0.05);
      transform: translateY(-1px);
      border-color: #e5e7eb;
    }

    .project-info h4, .task-info h4 {
      margin: 0 0 6px 0;
      font-size: 16px;
      font-weight: 600;
      color: #111827;
    }

    .project-info p, .task-info p {
      margin: 0;
      font-size: 14px;
      color: #6b7280;
      max-width: 280px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .project-meta, .task-meta {
      display: flex;
      flex-direction: column;
      align-items: flex-end;
      gap: 8px;
      flex-shrink: 0;
    }

    /* Status Chips - Clean Design */
    mat-chip {
      font-size: 11px;
      font-weight: 600;
      border-radius: 6px;
      border: none;
      padding: 4px 8px;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      box-shadow: 0 1px 2px rgba(0,0,0,0.1);
    }

    .status-active { 
      background: linear-gradient(135deg, #10b981 0%, #059669 100%); 
      color: white; 
    }
    .status-planning { 
      background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%); 
      color: white; 
    }
    .status-completed { 
      background: linear-gradient(135deg, #3b82f6 0%, #2563eb 100%); 
      color: white; 
    }
    .status-onhold { 
      background: linear-gradient(135deg, #ef4444 0%, #dc2626 100%); 
      color: white; 
    }
    .status-new { 
      background: linear-gradient(135deg, #6b7280 0%, #4b5563 100%); 
      color: white; 
    }
    .status-in-progress,
    .status-inprogress { 
      background: linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%); 
      color: white; 
    }
    .status-in-review,
    .status-inreview { 
      background: linear-gradient(135deg, #f97316 0%, #ea580c 100%); 
      color: white; 
    }
    .status-blocked { 
      background: linear-gradient(135deg, #dc2626 0%, #b91c1c 100%); 
      color: white; 
    }

    .priority-low { 
      color: #059669; 
      font-weight: 600;
    }
    .priority-medium { 
      color: #d97706; 
      font-weight: 600;
    }
    .priority-high { 
      color: #dc2626; 
      font-weight: 600;
    }
    .priority-critical { 
      color: #991b1b; 
      font-weight: 700;
    }

    .due-date {
      font-size: 12px;
      color: #6b7280;
      font-weight: 500;
    }

    .empty-state {
      text-align: center;
      padding: 48px 24px;
      color: #9ca3af;
    }

    .empty-state mat-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      margin-bottom: 16px;
      opacity: 0.4;
    }

    .empty-state p {
      font-size: 16px;
      margin: 0;
      font-weight: 500;
    }

    @media (max-width: 768px) {
      .dashboard-container {
        padding: 16px;
      }

      .header-content {
        padding: 24px;
      }

      .dashboard-header h1 {
        font-size: 28px;
      }

      .quick-actions-header {
        padding: 20px;
      }

      .action-buttons {
        justify-content: stretch;
      }

      .action-btn {
        flex: 1;
        justify-content: center;
        min-width: 0;
      }

      .stats-grid {
        grid-template-columns: 1fr;
        gap: 16px;
      }

      .content-grid {
        grid-template-columns: 1fr;
        gap: 16px;
      }

      .project-info p, .task-info p {
        max-width: 200px;
      }
    }

    @media (max-width: 480px) {
      .header-content {
        padding: 20px;
      }

      .dashboard-header h1 {
        font-size: 24px;
      }

      .quick-actions-header {
        padding: 16px;
      }

      .action-buttons {
        flex-direction: column;
      }

      .action-btn {
        width: 100%;
      }

      .stat-content {
        gap: 16px;
      }

      .stat-icon {
        width: 56px;
        height: 56px;
      }

      .stat-icon mat-icon {
        font-size: 24px;
        width: 24px;
        height: 24px;
      }

      .stat-details h3 {
        font-size: 28px;
      }

      .project-item, .task-item {
        flex-direction: column;
        align-items: flex-start;
        gap: 12px;
        padding: 16px;
      }

      .project-meta, .task-meta {
        align-items: flex-start;
        flex-direction: row;
        width: 100%;
        justify-content: space-between;
      }

      .project-info p, .task-info p {
        max-width: none;
        white-space: normal;
      }
    }
  `]
})
export class DashboardComponent implements OnInit {
  stats: DashboardStats | null = null;
  currentUser = this.authService.currentUserValue;

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  get canCreateProjects(): boolean {
    return this.authService.hasPermission('project.create') || 
           this.authService.hasPermission('*') || 
           this.authService.isProjectManager;
  }

  get isAdmin(): boolean {
    return this.authService.isAdmin;
  }

  logout(): void {
    this.authService.logout();
  }

  private loadDashboardData(): void {
    this.apiService.getDashboardStats().subscribe({
      next: (stats) => {
        this.stats = stats;
      },
      error: (error) => {
        console.error('Failed to load dashboard data:', error);
      }
    });
  }
}
