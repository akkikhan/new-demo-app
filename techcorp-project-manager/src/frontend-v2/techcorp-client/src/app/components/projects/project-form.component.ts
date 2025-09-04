import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { ApiService } from '../../services/api.service';
import { Project, ProjectStatus, ProjectPriority, User } from '../../models/index';

@Component({
  selector: 'app-project-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSnackBarModule
  ],
  template: `
    <div class="form-container">
      <mat-card>
        <mat-card-header>
          <mat-card-title>
            {{ isEdit ? 'Edit Project' : 'Create New Project' }}
          </mat-card-title>
          <mat-card-subtitle>
            {{ isEdit ? 'Update project details' : 'Fill in the details to create a new project' }}
          </mat-card-subtitle>
        </mat-card-header>

        <mat-card-content>
          <form [formGroup]="projectForm" (ngSubmit)="onSubmit()">
            <div class="form-row">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Project Name</mat-label>
                <input matInput formControlName="name" placeholder="Enter project name">
                <mat-error *ngIf="projectForm.get('name')?.hasError('required')">
                  Project name is required
                </mat-error>
              </mat-form-field>
            </div>

            <div class="form-row">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Description</mat-label>
                <textarea matInput formControlName="description" 
                         placeholder="Enter project description"
                         rows="4"></textarea>
              </mat-form-field>
            </div>

            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Status</mat-label>
                <mat-select formControlName="status">
                  <mat-option value="Planning">Planning</mat-option>
                  <mat-option value="Active">Active</mat-option>
                  <mat-option value="OnHold">On Hold</mat-option>
                  <mat-option value="Completed">Completed</mat-option>
                  <mat-option value="Cancelled">Cancelled</mat-option>
                </mat-select>
                <mat-error *ngIf="projectForm.get('status')?.hasError('required')">
                  Status is required
                </mat-error>
              </mat-form-field>

              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Priority</mat-label>
                <mat-select formControlName="priority">
                  <mat-option value="Low">Low</mat-option>
                  <mat-option value="Medium">Medium</mat-option>
                  <mat-option value="High">High</mat-option>
                  <mat-option value="Critical">Critical</mat-option>
                </mat-select>
                <mat-error *ngIf="projectForm.get('priority')?.hasError('required')">
                  Priority is required
                </mat-error>
              </mat-form-field>
            </div>

            <div class="form-row">
              <mat-form-field appearance="outline" class="half-width">
                <mat-label>Start Date</mat-label>
                <input matInput [matDatepicker]="startPicker" formControlName="startDate">
                <mat-datepicker-toggle matIconSuffix [for]="startPicker"></mat-datepicker-toggle>
                <mat-datepicker #startPicker></mat-datepicker>
              </mat-form-field>

              <mat-form-field appearance="outline" class="half-width">
                <mat-label>End Date</mat-label>
                <input matInput [matDatepicker]="endPicker" formControlName="endDate">
                <mat-datepicker-toggle matIconSuffix [for]="endPicker"></mat-datepicker-toggle>
                <mat-datepicker #endPicker></mat-datepicker>
              </mat-form-field>
            </div>

            <div class="form-row">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Project Manager</mat-label>
                <mat-select formControlName="managerId">
                  <mat-option value="">Select Manager</mat-option>
                  <mat-option *ngFor="let user of users" [value]="user.id">
                    {{ user.firstName }} {{ user.lastName }}
                  </mat-option>
                </mat-select>
              </mat-form-field>
            </div>
          </form>
        </mat-card-content>

        <mat-card-actions align="end">
          <button mat-button type="button" (click)="onCancel()">
            Cancel
          </button>
          <button mat-raised-button color="primary" 
                  type="submit" 
                  (click)="onSubmit()"
                  [disabled]="projectForm.invalid || isLoading">
            <mat-icon *ngIf="isLoading">refresh</mat-icon>
            {{ isEdit ? 'Update' : 'Create' }} Project
          </button>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
  styles: [`
    .form-container {
      padding: 24px;
      max-width: 800px;
      margin: 0 auto;
      background: #f8fafc;
      min-height: 100vh;
    }

    .form-row {
      display: flex;
      gap: 16px;
      margin-bottom: 8px;
    }

    .full-width {
      width: 100%;
    }

    .half-width {
      flex: 1;
    }

    mat-card {
      padding: 0;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
      border-radius: 12px;
      border: 1px solid #f1f5f9;
      background: #ffffff;
    }

    mat-card-header {
      padding: 24px 24px 16px;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      border-bottom: 1px solid #f1f5f9;
      margin-bottom: 0;
    }

    mat-card-title {
      color: #111827;
      font-size: 20px;
      font-weight: 600;
      margin: 0;
    }

    mat-card-subtitle {
      color: #6b7280;
      font-size: 14px;
      margin: 8px 0 0 0;
    }

    mat-card-content {
      padding: 24px;
    }

    mat-card-actions {
      padding: 16px 24px 24px;
      gap: 12px;
      border-top: 1px solid #f1f5f9;
      background: #fafbfc;
    }

    .mat-mdc-form-field {
      margin-bottom: 8px;
    }

    .mat-mdc-raised-button {
      border-radius: 8px;
      font-weight: 500;
      text-transform: none;
      box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
    }

    .mat-mdc-button {
      border-radius: 8px;
      font-weight: 500;
      text-transform: none;
      color: #6b7280;
    }

    @media (max-width: 768px) {
      .form-container {
        padding: 16px;
      }
      
      .form-row {
        flex-direction: column;
        gap: 0;
      }
      
      .half-width {
        width: 100%;
      }

      mat-card-header,
      mat-card-content,
      mat-card-actions {
        padding-left: 16px;
        padding-right: 16px;
      }
    }
  `]
})
export class ProjectFormComponent implements OnInit {
  projectForm: FormGroup;
  isEdit = false;
  isLoading = false;
  projectId?: number;
  users: User[] = [];

  constructor(
    private fb: FormBuilder,
    private apiService: ApiService,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar
  ) {
    this.projectForm = this.createForm();
  }

  ngOnInit() {
    this.loadUsers();
    this.checkEditMode();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      name: ['', [Validators.required]],
      description: [''],
      status: [ProjectStatus.Planning, [Validators.required]],
      priority: [ProjectPriority.Medium, [Validators.required]],
      startDate: [''],
      endDate: [''],
      managerId: ['']
    });
  }

  private checkEditMode() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit = true;
      this.projectId = parseInt(id);
      this.loadProject();
    }
  }

  private loadProject() {
    if (this.projectId) {
      this.apiService.getProject(this.projectId).subscribe({
        next: (project) => {
          this.projectForm.patchValue({
            name: project.name,
            description: project.description,
            status: project.status,
            priority: project.priority,
            startDate: project.startDate,
            endDate: project.endDate,
            managerId: project.managerId
          });
        },
        error: (error) => {
          this.snackBar.open('Error loading project', 'Close', { duration: 3000 });
          console.error('Error loading project:', error);
        }
      });
    }
  }

  private loadUsers() {
    this.apiService.getUsers().subscribe({
      next: (users) => {
        // Filter to show only users who can be project managers
        this.users = users.filter(user => 
          user.roles.some(role => 
            role.name === 'Administrator' || role.name === 'ProjectManager'
          )
        );
      },
      error: (error) => {
        console.error('Error loading users:', error);
      }
    });
  }

  onSubmit() {
    if (this.projectForm.valid) {
      this.isLoading = true;
      const formValue = this.projectForm.value;

      const projectData = {
        ...formValue,
        startDate: formValue.startDate || null,
        endDate: formValue.endDate || null,
        managerId: formValue.managerId || null
      };

      const operation = this.isEdit 
        ? this.apiService.updateProject(this.projectId!, projectData)
        : this.apiService.createProject(projectData);

      operation.subscribe({
        next: () => {
          this.isLoading = false;
          this.snackBar.open(
            `Project ${this.isEdit ? 'updated' : 'created'} successfully`, 
            'Close', 
            { duration: 3000 }
          );
          this.router.navigate(['/projects']);
        },
        error: (error) => {
          this.isLoading = false;
          this.snackBar.open(
            `Error ${this.isEdit ? 'updating' : 'creating'} project`, 
            'Close', 
            { duration: 3000 }
          );
          console.error('Error saving project:', error);
        }
      });
    }
  }

  onCancel() {
    this.router.navigate(['/projects']);
  }
}
