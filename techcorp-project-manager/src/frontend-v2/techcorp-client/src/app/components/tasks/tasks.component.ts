import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatMenuModule } from '@angular/material/menu';
import { MatTableModule } from '@angular/material/table';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Task, TaskStatus, TaskPriority, Project } from '../../models/index';

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatMenuModule,
    MatTableModule
  ],
  template: `
    <div class="tasks-container">
      <div class="header">
        <h1>Tasks</h1>
        <div class="actions">
          <mat-form-field appearance="outline" class="search-field">
            <mat-label>Search tasks</mat-label>
            <input matInput [(ngModel)]="searchQuery" (input)="filterTasks()" 
                   placeholder="Search by title, description...">
            <mat-icon matSuffix>search</mat-icon>
          </mat-form-field>
          
          <mat-form-field appearance="outline" class="filter-field">
            <mat-label>Filter by status</mat-label>
            <mat-select [(value)]="statusFilter" (selectionChange)="filterTasks()">
              <mat-option value="">All Status</mat-option>
              <mat-option value="New">New</mat-option>
              <mat-option value="InProgress">In Progress</mat-option>
              <mat-option value="InReview">In Review</mat-option>
              <mat-option value="Completed">Completed</mat-option>
              <mat-option value="Blocked">Blocked</mat-option>
              <mat-option value="Cancelled">Cancelled</mat-option>
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline" class="filter-field" *ngIf="projects.length > 0">
            <mat-label>Filter by project</mat-label>
            <mat-select [(value)]="projectFilter" (selectionChange)="filterTasks()">
              <mat-option value="">All Projects</mat-option>
              <mat-option *ngFor="let project of projects" [value]="project.id">
                {{ project.name }}
              </mat-option>
            </mat-select>
          </mat-form-field>
          
          <button mat-raised-button color="primary" *ngIf="canCreateTask">
            <mat-icon>add</mat-icon>
            New Task
          </button>
        </div>
      </div>

      <div class="tasks-grid">
        <mat-card *ngFor="let task of filteredTasks" class="task-card">
          <mat-card-header>
            <mat-card-title>{{ task.title }}</mat-card-title>
            <mat-card-subtitle>{{ task.description }}</mat-card-subtitle>
            <div class="card-actions">
              <button mat-icon-button [matMenuTriggerFor]="taskMenu">
                <mat-icon>more_vert</mat-icon>
              </button>
              <mat-menu #taskMenu="matMenu">
                <button mat-menu-item (click)="viewTask(task.id)">
                  <mat-icon>visibility</mat-icon>
                  <span>View Details</span>
                </button>
                <button mat-menu-item (click)="editTask(task.id)" *ngIf="canEditTask">
                  <mat-icon>edit</mat-icon>
                  <span>Edit</span>
                </button>
                <button mat-menu-item (click)="deleteTask(task.id)" *ngIf="canDeleteTask">
                  <mat-icon>delete</mat-icon>
                  <span>Delete</span>
                </button>
              </mat-menu>
            </div>
          </mat-card-header>
          
          <mat-card-content>
            <div class="task-info">
              <div class="status-priority">
                <mat-chip [color]="getStatusColor(task.status)" selected>
                  {{ getStatusLabel(task.status) }}
                </mat-chip>
                <mat-chip [color]="getPriorityColor(task.priority)" selected>
                  {{ task.priority }}
                </mat-chip>
              </div>
              
              <div class="task-details">
                <div class="detail-item" *ngIf="task.project">
                  <mat-icon>folder</mat-icon>
                  <span>{{ task.project.name }}</span>
                </div>
                <div class="detail-item" *ngIf="task.dueDate">
                  <mat-icon>schedule</mat-icon>
                  <span>Due: {{ task.dueDate | date:'MMM d, y' }}</span>
                </div>
                <div class="detail-item">
                  <mat-icon>person</mat-icon>
                  <span>{{ getTaskAssignees(task) }}</span>
                </div>
              </div>
            </div>
          </mat-card-content>
          
          <mat-card-actions>
            <button mat-button (click)="viewTask(task.id)">
              <mat-icon>visibility</mat-icon>
              View
            </button>
            <button mat-button (click)="updateTaskStatus(task)" *ngIf="canUpdateStatus(task)">
              <mat-icon>update</mat-icon>
              {{ getNextStatusAction(task.status) }}
            </button>
          </mat-card-actions>
        </mat-card>
      </div>

      <div *ngIf="filteredTasks.length === 0" class="empty-state">
        <mat-icon>task</mat-icon>
        <h3>No tasks found</h3>
        <p>{{ searchQuery ? 'Try adjusting your search criteria' : 'Create your first task to get started' }}</p>
        <button mat-raised-button color="primary" 
                *ngIf="canCreateTask && !searchQuery">
          <mat-icon>add</mat-icon>
          Create Task
        </button>
      </div>
    </div>
  `,
  styles: [`
    .tasks-container {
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

    .tasks-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(400px, 1fr));
      gap: 20px;
      margin-bottom: 24px;
    }

    .task-card {
      height: fit-content;
      border-radius: 12px !important;
      border: 1px solid #f1f5f9;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06) !important;
      transition: all 0.2s ease;
      background: #ffffff;
    }

    .task-card:hover {
      transform: translateY(-2px);
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1) !important;
    }

    mat-card-header {
      padding: 20px 20px 16px;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      border-bottom: 1px solid #f1f5f9;
      border-radius: 12px 12px 0 0;
    }

    .card-actions {
      margin-left: auto;
    }

    .task-info {
      display: flex;
      flex-direction: column;
      gap: 16px;
      padding: 20px;
    }

    .status-priority {
      display: flex;
      gap: 8px;
      flex-wrap: wrap;
    }

    .task-details {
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

    .empty-state {
      text-align: center;
      padding: 48px 24px;
      color: #6b7280;
      background: #ffffff;
      border-radius: 12px;
      border: 1px solid #f1f5f9;
    }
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

    @media (max-width: 768px) {
      .tasks-grid {
        grid-template-columns: 1fr;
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
    }
  `]
})
export class TasksComponent implements OnInit {
  tasks: Task[] = [];
  filteredTasks: Task[] = [];
  projects: Project[] = [];
  searchQuery = '';
  statusFilter = '';
  projectFilter = '';

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.loadTasks();
    this.loadProjects();
    
    // Check if filtering by project from query params
    const projectId = this.route.snapshot.queryParamMap.get('project');
    if (projectId) {
      this.projectFilter = projectId;
    }
  }

  get canCreateTask(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager', 'TeamMember']);
  }

  get canEditTask(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager', 'TeamMember']);
  }

  get canDeleteTask(): boolean {
    return this.authService.hasAnyRole(['Administrator', 'ProjectManager']);
  }

  loadTasks() {
    this.apiService.getTasks().subscribe(tasks => {
      this.tasks = tasks;
      this.filterTasks();
    });
  }

  loadProjects() {
    this.apiService.getProjects().subscribe(projects => {
      this.projects = projects;
    });
  }

  filterTasks() {
    let filtered = [...this.tasks];

    if (this.searchQuery) {
      const query = this.searchQuery.toLowerCase();
      filtered = filtered.filter(task => 
        task.title.toLowerCase().includes(query) ||
        (task.description && task.description.toLowerCase().includes(query))
      );
    }

    if (this.statusFilter) {
      filtered = filtered.filter(task => task.status === this.statusFilter as TaskStatus);
    }

    if (this.projectFilter) {
      filtered = filtered.filter(task => task.projectId === parseInt(this.projectFilter));
    }

    this.filteredTasks = filtered;
  }

  getStatusColor(status: TaskStatus): 'primary' | 'accent' | 'warn' {
    switch (status) {
      case TaskStatus.Completed: return 'primary';
      case TaskStatus.InProgress: return 'accent';
      case TaskStatus.Blocked:
      case TaskStatus.Cancelled: return 'warn';
      default: return 'primary';
    }
  }

  getStatusLabel(status: TaskStatus): string {
    switch (status) {
      case TaskStatus.New: return 'New';
      case TaskStatus.InProgress: return 'In Progress';
      case TaskStatus.InReview: return 'In Review';
      case TaskStatus.Completed: return 'Completed';
      case TaskStatus.Blocked: return 'Blocked';
      case TaskStatus.Cancelled: return 'Cancelled';
      default: return String(status);
    }
  }

  getPriorityColor(priority: TaskPriority): 'primary' | 'accent' | 'warn' {
    switch (priority) {
      case TaskPriority.Critical: return 'warn';
      case TaskPriority.High: return 'accent';
      default: return 'primary';
    }
  }

  getTaskAssignees(task: Task): string {
    if (!task.assignments || task.assignments.length === 0) {
      return 'Unassigned';
    }
    return task.assignments.map(a => a.user?.firstName).join(', ');
  }

  canUpdateStatus(task: Task): boolean {
    return this.canEditTask && task.status !== TaskStatus.Completed;
  }

  getNextStatusAction(status: TaskStatus): string {
    switch (status) {
      case TaskStatus.New: return 'Start';
      case TaskStatus.InProgress: return 'Review';
      case TaskStatus.InReview: return 'Complete';
      default: return 'Update';
    }
  }

  viewTask(id: number) {
    // TODO: Navigate to task detail
    console.log('View task:', id);
  }

  editTask(id: number) {
    // TODO: Navigate to task edit
    console.log('Edit task:', id);
  }

  deleteTask(id: number) {
    if (confirm('Are you sure you want to delete this task? This action cannot be undone.')) {
      this.apiService.deleteTask(id).subscribe(() => {
        this.loadTasks();
      });
    }
  }

  updateTaskStatus(task: Task) {
    let newStatus: TaskStatus;
    
    switch (task.status) {
      case TaskStatus.New:
        newStatus = TaskStatus.InProgress;
        break;
      case TaskStatus.InProgress:
        newStatus = TaskStatus.InReview;
        break;
      case TaskStatus.InReview:
        newStatus = TaskStatus.Completed;
        break;
      default:
        return;
    }

    this.apiService.updateTaskStatus(task.id, newStatus).subscribe(() => {
      this.loadTasks();
    });
  }
}
