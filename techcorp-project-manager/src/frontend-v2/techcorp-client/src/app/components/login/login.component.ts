import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
// import { MatSnackBarModule, MatSnackBar } from '@angular/material/snackbar';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  template: `
    <div class="login-container">
      <div class="login-card-container">
        <mat-card class="login-card">
          <mat-card-header>
            <div class="login-header">
              <div class="logo">
                <mat-icon class="logo-icon">business</mat-icon>
                <h1>TechCorp</h1>
              </div>
              <p class="subtitle">Project Management System</p>
            </div>
          </mat-card-header>
          
          <mat-card-content>
            <form [formGroup]="loginForm" (ngSubmit)="onSubmit()" class="login-form">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Username</mat-label>
                <input matInput 
                       formControlName="username" 
                       [class.mat-form-field-invalid]="loginForm.get('username')?.invalid && loginForm.get('username')?.touched"
                       autocomplete="username">
                <mat-icon matSuffix>person</mat-icon>
                <mat-error *ngIf="loginForm.get('username')?.hasError('required')">
                  Username is required
                </mat-error>
              </mat-form-field>

              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Password</mat-label>
                <input matInput 
                       [type]="hidePassword ? 'password' : 'text'"
                       formControlName="password"
                       [class.mat-form-field-invalid]="loginForm.get('password')?.invalid && loginForm.get('password')?.touched"
                       autocomplete="current-password">
                <button mat-icon-button matSuffix (click)="hidePassword = !hidePassword" type="button">
                  <mat-icon>{{hidePassword ? 'visibility_off' : 'visibility'}}</mat-icon>
                </button>
                <mat-error *ngIf="loginForm.get('password')?.hasError('required')">
                  Password is required
                </mat-error>
              </mat-form-field>

              <button mat-raised-button 
                      color="primary" 
                      type="submit" 
                      class="login-button"
                      [disabled]="loginForm.invalid || loading">
                <mat-spinner *ngIf="loading" diameter="20"></mat-spinner>
                <span *ngIf="!loading">Sign In</span>
                <span *ngIf="loading">Signing In...</span>
              </button>
            </form>
          </mat-card-content>
          
          <mat-card-actions class="demo-accounts">
            <div class="demo-section">
              <h3>Demo Accounts</h3>
              <div class="demo-buttons">
                <button mat-stroked-button (click)="loginAs('admin')" class="demo-button admin">
                  <mat-icon>admin_panel_settings</mat-icon>
                  Admin
                </button>
                <button mat-stroked-button (click)="loginAs('pm')" class="demo-button pm">
                  <mat-icon>engineering</mat-icon>
                  Project Manager
                </button>
                <button mat-stroked-button (click)="loginAs('developer')" class="demo-button dev">
                  <mat-icon>code</mat-icon>
                  Developer
                </button>
                <button mat-stroked-button (click)="loginAs('viewer')" class="demo-button viewer">
                  <mat-icon>visibility</mat-icon>
                  Viewer
                </button>
              </div>
            </div>
          </mat-card-actions>
        </mat-card>
      </div>
    </div>
  `,
  styles: [`
    .login-container {
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      padding: 24px;
    }

    .login-card-container {
      width: 100%;
      max-width: 420px;
    }

    .login-card {
      padding: 0;
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
      border-radius: 16px;
      overflow: hidden;
      border: none;
      background: #ffffff;
    }

    .login-header {
      text-align: center;
      padding: 40px 32px 24px;
      background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%);
      color: #1f2937;
    }

    .logo {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 12px;
      margin-bottom: 16px;
    }

    .logo-icon {
      font-size: 2rem;
      width: 2rem;
      height: 2rem;
      color: #6366f1;
    }

    .logo h1 {
      margin: 0;
      font-size: 1.75rem;
      font-weight: 600;
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
    }

    .subtitle {
      margin: 0;
      color: #6b7280;
      font-size: 0.875rem;
      font-weight: 500;
    }

    .login-form {
      padding: 32px;
      display: flex;
      flex-direction: column;
      gap: 20px;
      background: #ffffff;
    }

    .full-width {
      width: 100%;
    }

    .mat-mdc-form-field {
      font-size: 16px;
    }

    .login-button {
      height: 48px;
      font-size: 0.875rem;
      font-weight: 600;
      margin-top: 8px;
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
      border-radius: 8px;
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06);
      border: none;
      transition: all 0.2s ease;
    }

    .login-button:hover:not(:disabled) {
      transform: translateY(-1px);
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
    }

    .demo-accounts {
      padding: 24px 32px 32px;
      background: linear-gradient(135deg, #f9fafb 0%, #f3f4f6 100%);
      border-top: 1px solid #f3f4f6;
    }

    .demo-section h3 {
      margin: 0 0 16px 0;
      color: #374151;
      font-size: 0.875rem;
      font-weight: 600;
      text-align: center;
    }

    .demo-buttons {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 8px;
    }

    .demo-button {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 6px;
      padding: 10px 12px;
      font-size: 0.8rem;
      font-weight: 500;
      border-radius: 6px;
      border: 1px solid #e5e7eb;
      background: #ffffff;
      transition: all 0.2s ease;
    }

    .demo-button.admin {
      color: #dc2626;
      border-color: #fecaca;
      background: #fef2f2;
    }

    .demo-button.admin:hover {
      border-color: #f87171;
      background: #fee2e2;
    }

    .demo-button.pm {
      color: #ea580c;
      border-color: #fed7aa;
      background: #fff7ed;
    }

    .demo-button.pm:hover {
      border-color: #fdba74;
      background: #fed7aa;
    }

    .demo-button.dev {
      color: #059669;
      border-color: #a7f3d0;
      background: #ecfdf5;
    }

    .demo-button.dev:hover {
      border-color: #6ee7b7;
      background: #d1fae5;
    }

    .demo-button.viewer {
      color: #4b5563;
      border-color: #e5e7eb;
      background: #f9fafb;
    }

    .demo-button.viewer:hover {
      border-color: #d1d5db;
      background: #f3f4f6;
    }

    .demo-button:hover {
      transform: translateY(-1px);
      box-shadow: 0 2px 4px -1px rgba(0, 0, 0, 0.1);
    }

    @media (max-width: 480px) {
      .login-container {
        padding: 16px;
      }
      
      .login-header {
        padding: 32px 24px 24px;
      }
      
      .login-form {
        padding: 24px;
        gap: 20px;
      }
      
      .demo-accounts {
        padding: 20px 24px 24px;
      }
      
      .demo-buttons {
        grid-template-columns: 1fr;
        gap: 10px;
      }
    }
  `]
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;
  loading = false;
  hidePassword = true;
  returnUrl: string = '/dashboard';

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.loginForm = this.formBuilder.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    // Redirect if already logged in
    if (this.authService.isAuthenticated) {
      this.router.navigate(['/dashboard']);
      return;
    }

    // Get return url from route parameters or default to dashboard
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/dashboard';
  }

  onSubmit(): void {
    if (this.loginForm.invalid) {
      return;
    }

    this.loading = true;
    
    this.authService.login(this.loginForm.value).subscribe({
      next: (response) => {
        this.loading = false;
        console.log('Login successful:', response);
        this.router.navigate([this.returnUrl]);
      },
      error: (error) => {
        this.loading = false;
        console.error('Login failed:', error);
      }
    });
  }

  loginAs(userType: string): void {
    const credentials = {
      admin: { username: 'admin', password: 'admin123' },
      pm: { username: 'pm', password: 'pm123' },
      developer: { username: 'developer', password: 'dev123' },
      viewer: { username: 'viewer', password: 'viewer123' }
    };

    const cred = credentials[userType as keyof typeof credentials];
    if (cred) {
      this.loginForm.patchValue(cred);
      this.onSubmit();
    }
  }
}
