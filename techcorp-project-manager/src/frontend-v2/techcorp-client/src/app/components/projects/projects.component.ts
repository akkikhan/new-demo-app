import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatMenuModule } from '@angular/material/menu';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Project, ProjectStatus, Task, TaskStatus } from '../../models/index';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatMenuModule,
    MatTableModule,
    MatPaginatorModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule
  ],
  template: `
    <div class="projects-container">
      <div class="header">
        <h1>Projects</h1>
        <div class="actions">
          <mat-form-field appearance="outline" class="search-field">
            <mat-label>Search projects</mat-label>
            <input matInput [(ngModel)]="searchQuery" (input)="filterProjects()" 
                   placeholder="Search by name, description...">
            <mat-icon matSuffix>search</mat-icon>
          </mat-form-field>
          
          <mat-form-field appearance="outline" class="filter-field">
            <mat-label>Filter by status</mat-label>
            <mat-select [(value)]="statusFilter" (selectionChange)="filterProjects()">
              <mat-option value="">All Status</mat-option>
              <mat-option value="Planning">Planning</mat-option>
              <mat-option value="Active">Active</mat-option>
              <mat-option value="OnHold">On Hold</mat-option>
              <mat-option value="Completed">Completed</mat-option>
              <mat-option value="Cancelled">Cancelled</mat-option>
            </mat-select>
          </mat-form-field>
          
          <button mat-raised-button color="primary" 
                  routerLink="/projects/new"
                  *ngIf="canCreateProject">
            <mat-icon>add</mat-icon>
            New Project
          </button>
        </div>
      </div>

      <div class="projects-grid">
        <mat-card *ngFor="let project of filteredProjects" class="project-card">
          <mat-card-header>
            <mat-card-title>{{ project.name }}</mat-card-title>
            <mat-card-subtitle>{{ project.description }}</mat-card-subtitle>
            <div class="card-actions">
              <button mat-icon-button [matMenuTriggerFor]="projectMenu">
                <mat-icon>more_vert</mat-icon>
              </button>
              <mat-menu #projectMenu="matMenu">
                <button mat-menu-item (click)="viewProject(project.id)">
                  <mat-icon>visibility</mat-icon>
                  <span>View Details</span>
                </button>
                <button mat-menu-item (click)="editProject(project.id)" 
                        *ngIf="canEditProject">
                  <mat-icon>edit</mat-icon>
                  <span>Edit</span>
                </button>
                <button mat-menu-item (click)="deleteProject(project.id)" 
                        *ngIf="canDeleteProject">
                  <mat-icon>delete</mat-icon>
                  <span>Delete</span>
                </button>
              </mat-menu>
            </div>
          </mat-card-header>
          
          <mat-card-content>
            <div class="project-info">
              <div class="status-chip">
                <mat-chip [color]="getStatusColor(project.status)" selected>
                  {{ getStatusLabel(project.status) }}
                </mat-chip>
              </div>
              
              <div class="project-details">
                <div class="detail-item">
                  <mat-icon>person</mat-icon>
                  <span>{{ project.manager?.firstName || 'Unassigned' }}</span>
                </div>
                <div class="detail-item">
                  <mat-icon>group</mat-icon>
                  <span>{{ project.tasks?.length || 0 }} tasks</span>
                </div>
                <div class="detail-item">
                  <mat-icon>task</mat-icon>
                  <span>{{ project.tasks?.length || 0 }} tasks</span>
                </div>
                <div class="detail-item">
                  <mat-icon>schedule</mat-icon>
                  <span>Due: {{ project.endDate | date:'MMM d, y' }}</span>
                </div>
              </div>
              
              <div class="progress-section" *ngIf="project.status !== 'Planning'">
                <div class="progress-label">
                  <span>Progress</span>
                  <span>{{ getProjectProgress(project) }}%</span>
                </div>
                <div class="progress-bar">
                  <div class="progress-fill" 
                       [style.width]="getProjectProgress(project) + '%'"></div>
                </div>
              </div>
            </div>
          </mat-card-content>
          
          <mat-card-actions>
            <button mat-button (click)="viewProject(project.id)">
              <mat-icon>visibility</mat-icon>
              View
            </button>
            <button mat-button (click)="viewTasks(project.id)">
              <mat-icon>task</mat-icon>
              Tasks ({{ project.tasks?.length || 0 }})
            </button>
          </mat-card-actions>
        </mat-card>
      </div>

      <div *ngIf="filteredProjects.length === 0" class="empty-state">
        <mat-icon>folder_open</mat-icon>
        <h3>No projects found</h3>
        <p>{{ searchQuery ? 'Try adjusting your search criteria' : 'Create your first project to get started' }}</p>
        <button mat-raised-button color="primary" 
                routerLink="/projects/new"
                *ngIf="canCreateProject && !searchQuery">
          <mat-icon>add</mat-icon>
          Create Project
        </button>
      </div>
    </div>
  `,
  styles: [`
    .projects-container {
      padding: 24px;
      max-width: 1200px;
      margin: 0 auto;
      background: #f8fafc;
      min-height: 100vh;
    }

    .header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 24px;
      gap: 16px;
      flex-wrap: wrap;
      background: #ffffff;
      padding: 24px;
      border-radius: 12px;
      border: 1px solid #f1f5f9;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
    }

    .header h1 {
      margin: 0;
      font-size: 1.75rem;
      font-weight: 600;
      color: #111827;
    }

    .actions {
      display: flex;
      gap: 12px;
      align-items: center;
      flex-wrap: wrap;
    }

    .search-field,
    .filter-field {
      min-width: 180px;
    }

    .mat-mdc-form-field {
      margin-bottom: 0;
    }

    .projects-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(400px, 1fr));
      gap: 20px;
      margin-bottom: 24px;
    }

    .project-card {
      height: fit-content;
      border-radius: 12px !important;
      border: 1px solid #f1f5f9;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06) !important;
      transition: all 0.2s ease;
      background: #ffffff;
    }

    .project-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1) !important;
    }

    mat-card-header {
      padding: 20px 20px 16px;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      border-bottom: 1px solid #f1f5f9;
      border-radius: 12px 12px 0 0;
    }

    mat-card-title {
      font-size: 1.25rem !important;
      font-weight: 600 !important;
      color: #111827 !important;
      margin-bottom: 8px !important;
    }

    mat-card-subtitle {
      color: #6b7280 !important;
      font-size: 0.875rem !important;
      line-height: 1.5 !important;
    }

    .card-actions {
      margin-left: auto;
    }

    .project-info {
      display: flex;
      flex-direction: column;
      gap: 16px;
      padding: 20px;
    }

    .status-chip {
      display: flex;
      justify-content: flex-start;
    }

    .status-chip mat-chip {
      border-radius: 8px !important;
      font-weight: 500 !important;
      font-size: 0.75rem !important;
    }

    .project-details {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .detail-item {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 0.875rem;
      color: #6b7280;
    }

    .detail-item mat-icon {
      font-size: 18px;
      width: 18px;
      height: 18px;
      color: #9ca3af;
    }

    .progress-section {
      margin-top: 12px;
    }

    .progress-label {
      display: flex;
      justify-content: space-between;
      font-size: 0.75rem;
      font-weight: 500;
      margin-bottom: 6px;
      color: #6b7280;
    }

    .progress-bar {
      height: 6px;
      background: #f1f5f9;
      border-radius: 3px;
      overflow: hidden;
    }

    .progress-fill {
      height: 100%;
      background: linear-gradient(90deg, #3b82f6 0%, #6366f1 100%);
      transition: width 0.3s ease;
      border-radius: 3px;
    }

    mat-card-actions {
      padding: 16px 20px !important;
      background: #fafbfc;
      border-top: 1px solid #f1f5f9;
    }

    .empty-state {
      text-align: center;
      padding: 48px 24px;
      color: #6b7280;
      background: #ffffff;
      border-radius: 12px;
      border: 1px solid #f1f5f9;
      color: #6b7280;
      background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%);
      border-radius: 20px;
      box-shadow: 0 4px 6px rgba(0,0,0,0.05), 0 1px 3px rgba(0,0,0,0.1);
    }

    .empty-state mat-icon {
      font-size: 80px;
      width: 80px;
      height: 80px;
      margin-bottom: 24px;
      opacity: 0.6;
      color: #9ca3af;
    }

    .empty-state h3 {
      margin: 0 0 12px 0;
      font-size: 1.5rem;
      font-weight: 700;
      color: #374151;
    }

    .empty-state p {
      margin: 0 0 32px 0;
      font-size: 1rem;
      font-weight: 500;
      color: #6b7280;
    }

    .empty-state button {
      border-radius: 12px !important;
      padding: 12px 24px !important;
      font-weight: 700 !important;
    }

    @media (max-width: 768px) {
      .projects-container {
        padding: 16px;
      }

      .header {
        padding: 20px;
        border-radius: 16px;
      }

      .header h1 {
        font-size: 1.875rem;
      }

      .projects-grid {
        grid-template-columns: 1fr;
        gap: 20px;
      }
      
      .header {
        flex-direction: column;
        align-items: stretch;
      }
      
      .actions {
        flex-direction: column;
      }
      
      .search-field,
      .filter-field {
        min-width: unset;
      }

      .project-info {
        padding: 16px 20px;
      }

      .progress-section {
        padding: 12px;
      }
    }
  `]
})
export class ProjectsComponent implements OnInit {
  projects: Project[] = [];
  filteredProjects: Project[] = [];
  searchQuery = '';
  statusFilter = '';

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadProjects();
  }

  get canCreateProject(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager']);
  }

  get canEditProject(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager']);
  }

  get canDeleteProject(): boolean {
    return this.authService.hasRole('Administrator');
  }

  loadProjects() {
    this.apiService.getProjects().subscribe(projects => {
      this.projects = projects;
      this.filterProjects();
    });
  }

  filterProjects() {
    let filtered = [...this.projects];

    if (this.searchQuery) {
      const query = this.searchQuery.toLowerCase();
      filtered = filtered.filter(project => 
        project.name.toLowerCase().includes(query) ||
        (project.description && project.description.toLowerCase().includes(query))
      );
    }

    if (this.statusFilter) {
      filtered = filtered.filter(project => project.status === this.statusFilter as ProjectStatus);
    }

    this.filteredProjects = filtered;
  }

  getStatusColor(status: ProjectStatus): 'primary' | 'accent' | 'warn' {
    switch (status) {
      case ProjectStatus.Completed: return 'primary';
      case ProjectStatus.Active: return 'accent';
      case ProjectStatus.OnHold:
      case ProjectStatus.Cancelled: return 'warn';
      default: return 'primary';
    }
  }

  getStatusLabel(status: ProjectStatus): string {
    switch (status) {
      case ProjectStatus.Planning: return 'Planning';
      case ProjectStatus.Active: return 'Active';
      case ProjectStatus.OnHold: return 'On Hold';
      case ProjectStatus.Completed: return 'Completed';
      case ProjectStatus.Cancelled: return 'Cancelled';
      default: return String(status);
    }
  }

  getProjectProgress(project: Project): number {
    if (!project.tasks || project.tasks.length === 0) return 0;
    const completedTasks = project.tasks.filter((task: Task) => task.status === TaskStatus.Completed).length;
    return Math.round((completedTasks / project.tasks.length) * 100);
  }

  viewProject(id: number) {
    this.router.navigate(['/projects', id.toString()]);
  }

  editProject(id: number) {
    this.router.navigate(['/projects', id.toString(), 'edit']);
  }

  viewTasks(projectId: number) {
    this.router.navigate(['/tasks'], { queryParams: { project: projectId.toString() } });
  }

  deleteProject(id: number) {
    if (confirm('Are you sure you want to delete this project? This action cannot be undone.')) {
      this.apiService.deleteProject(id).subscribe(() => {
        this.loadProjects();
      });
    }
  }
}
