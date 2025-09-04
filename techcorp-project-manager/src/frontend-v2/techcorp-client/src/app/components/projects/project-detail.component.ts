import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTableModule } from '@angular/material/table';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Project, Task, User } from '../../models/index';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-project-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatTabsModule,
    MatTableModule,
    MatProgressBarModule
  ],
  template: `
    <div class="project-detail-container" *ngIf="project">
      <div class="header">
        <div class="title-section">
          <h1>{{ project.name }}</h1>
          <mat-chip [color]="getStatusColor(project.status)" selected>
            {{ project.status }}
          </mat-chip>
        </div>
        <div class="actions" *ngIf="canEditProject">
          <button mat-raised-button color="primary" [routerLink]="['/projects', project.id, 'edit']">
            <mat-icon>edit</mat-icon>
            Edit Project
          </button>
        </div>
      </div>

      <div class="project-overview">
        <mat-card>
          <mat-card-header>
            <mat-card-title>Project Overview</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="overview-grid">
              <div class="overview-item">
                <label>Description</label>
                <p>{{ project.description || 'No description provided' }}</p>
              </div>
              <div class="overview-item">
                <label>Project Manager</label>
                <p>{{ project.manager?.firstName || 'Unassigned' }} {{ project.manager?.lastName || '' }}</p>
              </div>
              <div class="overview-item">
                <label>Priority</label>
                <mat-chip [color]="getPriorityColor(project.priority)" selected>
                  {{ project.priority }}
                </mat-chip>
              </div>
              <div class="overview-item">
                <label>Start Date</label>
                <p>{{ project.startDate ? (project.startDate | date:'MMM d, y') : 'Not set' }}</p>
              </div>
              <div class="overview-item">
                <label>End Date</label>
                <p>{{ project.endDate ? (project.endDate | date:'MMM d, y') : 'Not set' }}</p>
              </div>
              <div class="overview-item">
                <label>Progress</label>
                <div class="progress-container">
                  <span>{{ getProjectProgress() }}%</span>
                  <mat-progress-bar mode="determinate" [value]="getProjectProgress()"></mat-progress-bar>
                </div>
              </div>
            </div>
          </mat-card-content>
        </mat-card>
      </div>

      <mat-tab-group class="project-tabs">
        <mat-tab label="Tasks ({{ project.tasks.length }})">
          <div class="tab-content">
            <div class="tasks-header">
              <h3>Project Tasks</h3>
              <button mat-raised-button color="primary" *ngIf="canCreateTask">
                <mat-icon>add</mat-icon>
                Add Task
              </button>
            </div>
            
            <div class="tasks-grid" *ngIf="project.tasks.length > 0; else noTasks">
              <mat-card *ngFor="let task of project.tasks" class="task-card">
                <mat-card-header>
                  <mat-card-title>{{ task.title }}</mat-card-title>
                  <mat-card-subtitle>{{ task.description }}</mat-card-subtitle>
                </mat-card-header>
                <mat-card-content>
                  <div class="task-info">
                    <mat-chip [color]="getTaskStatusColor(task.status)" selected>
                      {{ task.status }}
                    </mat-chip>
                    <div class="task-details">
                      <span><mat-icon>schedule</mat-icon> Due: {{ task.dueDate | date:'MMM d' }}</span>
                      <span><mat-icon>person</mat-icon> {{ getTaskAssignees(task) }}</span>
                    </div>
                  </div>
                </mat-card-content>
              </mat-card>
            </div>

            <ng-template #noTasks>
              <div class="empty-state">
                <mat-icon>task</mat-icon>
                <h3>No tasks yet</h3>
                <p>Create the first task to start organizing work for this project.</p>
                <button mat-raised-button color="primary" *ngIf="canCreateTask">
                  <mat-icon>add</mat-icon>
                  Create First Task
                </button>
              </div>
            </ng-template>
          </div>
        </mat-tab>

        <mat-tab label="Team">
          <div class="tab-content">
            <h3>Project Team</h3>
            <div class="team-section">
              <div class="team-member" *ngIf="project.manager">
                <mat-icon>person</mat-icon>
                <div class="member-info">
                  <strong>{{ project.manager.firstName }} {{ project.manager.lastName }}</strong>
                  <span>Project Manager</span>
                </div>
              </div>
              <!-- Add team members list here when available -->
            </div>
          </div>
        </mat-tab>

        <mat-tab label="Documents">
          <div class="tab-content">
            <h3>Project Documents</h3>
            <div class="empty-state">
              <mat-icon>folder_open</mat-icon>
              <h3>No documents yet</h3>
              <p>Upload documents related to this project.</p>
              <button mat-raised-button color="primary">
                <mat-icon>upload</mat-icon>
                Upload Document
              </button>
            </div>
          </div>
        </mat-tab>
      </mat-tab-group>
    </div>

    <div *ngIf="!project" class="loading-state">
      <mat-icon>refresh</mat-icon>
      <p>Loading project details...</p>
    </div>
  `,
  styles: [`
    .project-detail-container {
      padding: 24px;
      max-width: 1200px;
      margin: 0 auto;
    }

    .header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 24px;
      flex-wrap: wrap;
      gap: 16px;
    }

    .title-section {
      display: flex;
      align-items: center;
      gap: 16px;
      flex-wrap: wrap;
    }

    .title-section h1 {
      margin: 0;
      font-size: 2rem;
      font-weight: 500;
    }

    .project-overview {
      margin-bottom: 24px;
    }

    .overview-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 24px;
      margin-top: 16px;
    }

    .overview-item label {
      font-weight: 500;
      color: rgba(0,0,0,0.6);
      display: block;
      margin-bottom: 8px;
      font-size: 0.875rem;
    }

    .overview-item p {
      margin: 0;
      font-size: 1rem;
    }

    .progress-container {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .progress-container span {
      font-weight: 500;
    }

    .project-tabs {
      margin-top: 24px;
    }

    .tab-content {
      padding: 24px 0;
    }

    .tasks-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 24px;
    }

    .tasks-header h3 {
      margin: 0;
    }

    .tasks-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
      gap: 16px;
    }

    .task-card {
      height: fit-content;
    }

    .task-info {
      display: flex;
      flex-direction: column;
      gap: 12px;
    }

    .task-details {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .task-details span {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 0.875rem;
      color: rgba(0,0,0,0.6);
    }

    .task-details mat-icon {
      font-size: 16px;
      width: 16px;
      height: 16px;
    }

    .team-section {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }

    .team-member {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 16px;
      border: 1px solid #e0e0e0;
      border-radius: 8px;
    }

    .member-info {
      display: flex;
      flex-direction: column;
    }

    .member-info strong {
      font-weight: 500;
    }

    .member-info span {
      font-size: 0.875rem;
      color: rgba(0,0,0,0.6);
    }

    .empty-state {
      text-align: center;
      padding: 48px 24px;
      color: rgba(0,0,0,0.6);
    }

    .empty-state mat-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      margin-bottom: 16px;
      opacity: 0.5;
    }

    .empty-state h3 {
      margin: 0 0 8px 0;
    }

    .empty-state p {
      margin: 0 0 24px 0;
    }

    .loading-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 48px;
      color: rgba(0,0,0,0.6);
    }

    .loading-state mat-icon {
      font-size: 48px;
      width: 48px;
      height: 48px;
      margin-bottom: 16px;
      animation: spin 1s linear infinite;
    }

    @keyframes spin {
      0% { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
    }

    @media (max-width: 768px) {
      .header {
        flex-direction: column;
        align-items: stretch;
      }
      
      .overview-grid {
        grid-template-columns: 1fr;
      }
      
      .tasks-grid {
        grid-template-columns: 1fr;
      }
      
      .tasks-header {
        flex-direction: column;
        align-items: stretch;
        gap: 16px;
      }
    }
  `]
})
export class ProjectDetailComponent implements OnInit {
  project?: Project;
  projectId: number;

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private route: ActivatedRoute
  ) {
    this.projectId = parseInt(this.route.snapshot.paramMap.get('id') || '0');
  }

  ngOnInit() {
    this.loadProject();
  }

  get canEditProject(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager']);
  }

  get canCreateTask(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager', 'TeamMember']);
  }

  loadProject() {
    this.apiService.getProject(this.projectId).subscribe({
      next: (project) => {
        this.project = project;
      },
      error: (error) => {
        console.error('Error loading project:', error);
      }
    });
  }

  getStatusColor(status: string): 'primary' | 'accent' | 'warn' {
    switch (status) {
      case 'Completed': return 'primary';
      case 'Active': return 'accent';
      case 'OnHold':
      case 'Cancelled': return 'warn';
      default: return 'primary';
    }
  }

  getPriorityColor(priority: string): 'primary' | 'accent' | 'warn' {
    switch (priority) {
      case 'Critical': return 'warn';
      case 'High': return 'accent';
      default: return 'primary';
    }
  }

  getTaskStatusColor(status: string): 'primary' | 'accent' | 'warn' {
    switch (status) {
      case 'Completed': return 'primary';
      case 'InProgress': return 'accent';
      case 'Blocked': return 'warn';
      default: return 'primary';
    }
  }

  getProjectProgress(): number {
    if (!this.project || !this.project.tasks || this.project.tasks.length === 0) {
      return 0;
    }
    const completed = this.project.tasks.filter(task => task.status === 'Completed').length;
    return Math.round((completed / this.project.tasks.length) * 100);
  }

  getTaskAssignees(task: Task): string {
    if (!task.assignments || task.assignments.length === 0) {
      return 'Unassigned';
    }
    return task.assignments.map(a => a.user?.firstName).join(', ');
  }
}
