import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  imports: [CommonModule, RouterModule, MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <div class="unauthorized-container">
      <mat-card>
        <mat-card-content>
          <div class="error-content">
            <mat-icon color="warn">block</mat-icon>
            <h1>Access Denied</h1>
            <p>You don't have permission to access this page.</p>
            <p>Please contact your administrator if you believe this is an error.</p>
            <button mat-raised-button color="primary" routerLink="/dashboard">
              <mat-icon>home</mat-icon>
              Go to Dashboard
            </button>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .unauthorized-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 60vh;
      padding: 24px;
    }

    .error-content {
      text-align: center;
      padding: 48px;
    }

    .error-content mat-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      margin-bottom: 24px;
    }

    .error-content h1 {
      margin: 0 0 16px 0;
      color: #f44336;
    }

    .error-content p {
      margin: 0 0 16px 0;
      color: rgba(0,0,0,0.6);
    }

    .error-content button {
      margin-top: 24px;
    }
  `]
})
export class UnauthorizedComponent {}
