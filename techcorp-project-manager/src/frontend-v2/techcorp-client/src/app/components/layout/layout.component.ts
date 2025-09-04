import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterModule } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from '../../services/auth.service';
import { AuthUser } from '../../models';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterModule,
    MatToolbarModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    MatDividerModule
  ],
  template: `
    <div class="app-container">
      <mat-sidenav-container class="sidenav-container">
        <mat-sidenav #drawer class="sidenav" fixedInViewport="true">
          <div class="sidenav-header">
            <div class="logo">
              <mat-icon class="logo-icon">business</mat-icon>
              <span class="logo-text">TechCorp</span>
            </div>
            <div class="user-info" *ngIf="currentUser">
              <div class="user-avatar">
                <mat-icon>person</mat-icon>
              </div>
              <div class="user-details">
                <div class="user-name">{{currentUser.firstName}} {{currentUser.lastName}}</div>
                <div class="user-role">{{getUserRoleDisplay()}}</div>
              </div>
            </div>
          </div>

          <mat-nav-list class="nav-list">
            <a mat-list-item routerLink="/dashboard" routerLinkActive="active-link">
              <mat-icon matListItemIcon>dashboard</mat-icon>
              <span matListItemTitle>Dashboard</span>
            </a>

            <a mat-list-item 
               routerLink="/projects" 
               routerLinkActive="active-link"
               *ngIf="hasPermission('project.view')">
              <mat-icon matListItemIcon>folder</mat-icon>
              <span matListItemTitle>Projects</span>
            </a>

            <a mat-list-item 
               routerLink="/tasks" 
               routerLinkActive="active-link"
               *ngIf="hasPermission('task.view')">
              <mat-icon matListItemIcon>assignment</mat-icon>
              <span matListItemTitle>Tasks</span>
            </a>

            <a mat-list-item 
               routerLink="/users" 
               routerLinkActive="active-link"
               *ngIf="hasPermission('user.view') || isAdmin">
              <mat-icon matListItemIcon>people</mat-icon>
              <span matListItemTitle>Team</span>
            </a>

            <mat-divider></mat-divider>

            <a mat-list-item 
               routerLink="/reports" 
               routerLinkActive="active-link"
               *ngIf="isProjectManager || isAdmin">
              <mat-icon matListItemIcon>analytics</mat-icon>
              <span matListItemTitle>Reports</span>
            </a>

            <a mat-list-item 
               routerLink="/admin" 
               routerLinkActive="active-link"
               *ngIf="isAdmin">
              <mat-icon matListItemIcon>admin_panel_settings</mat-icon>
              <span matListItemTitle>Administration</span>
            </a>

            <mat-divider></mat-divider>

            <a mat-list-item routerLink="/profile" routerLinkActive="active-link">
              <mat-icon matListItemIcon>account_circle</mat-icon>
              <span matListItemTitle>Profile</span>
            </a>

            <button mat-list-item (click)="logout()" class="logout-button">
              <mat-icon matListItemIcon>exit_to_app</mat-icon>
              <span matListItemTitle>Logout</span>
            </button>
          </mat-nav-list>
        </mat-sidenav>

        <mat-sidenav-content>
          <mat-toolbar class="toolbar">
            <button mat-icon-button (click)="drawer.toggle()" class="menu-button">
              <mat-icon>menu</mat-icon>
            </button>
            
            <span class="toolbar-title">{{getPageTitle()}}</span>
            
            <div class="toolbar-spacer"></div>
            
            <button mat-icon-button [matMenuTriggerFor]="userMenu">
              <mat-icon>account_circle</mat-icon>
            </button>
          </mat-toolbar>

          <mat-menu #userMenu="matMenu">
            <div class="user-menu-header">
              <div class="user-menu-info" *ngIf="currentUser">
                <div class="user-menu-name">{{currentUser.firstName}} {{currentUser.lastName}}</div>
                <div class="user-menu-email">{{currentUser.email}}</div>
              </div>
            </div>
            <mat-divider></mat-divider>
            <button mat-menu-item routerLink="/profile">
              <mat-icon>person</mat-icon>
              <span>Profile</span>
            </button>
            <button mat-menu-item routerLink="/settings">
              <mat-icon>settings</mat-icon>
              <span>Settings</span>
            </button>
            <mat-divider></mat-divider>
            <button mat-menu-item (click)="logout()">
              <mat-icon>exit_to_app</mat-icon>
              <span>Logout</span>
            </button>
          </mat-menu>

          <main class="main-content">
            <router-outlet></router-outlet>
          </main>
        </mat-sidenav-content>
      </mat-sidenav-container>
    </div>
  `,
  styles: [`
    .app-container {
      height: 100vh;
      overflow: hidden;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
    }

    .sidenav-container {
      height: 100%;
    }

    .sidenav {
      width: 280px;
      background: linear-gradient(180deg, #ffffff 0%, #fafbfc 100%);
      color: #374151;
      border-right: 1px solid #f3f4f6;
      box-shadow: none;
    }

    .sidenav-header {
      padding: 24px;
      background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%);
      border-bottom: 1px solid #f3f4f6;
    }

    .logo {
      display: flex;
      align-items: center;
      gap: 12px;
      margin-bottom: 20px;
    }

    .logo-icon {
      font-size: 2rem;
      width: 2rem;
      height: 2rem;
      color: #6366f1;
      filter: none;
    }

    .logo-text {
      font-size: 1.375rem;
      font-weight: 700;
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
    }

    .user-info {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 16px;
      background: linear-gradient(135deg, #f1f5f9 0%, #e2e8f0 100%);
      border-radius: 12px;
      box-shadow: none;
      border: 1px solid #e5e7eb;
    }

    .user-avatar {
      width: 40px;
      height: 40px;
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      border-radius: 50%;
      display: flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
      box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
    }

    .user-avatar mat-icon {
      color: white;
      font-size: 1.25rem;
    }

    .user-details {
      flex: 1;
      min-width: 0;
    }

    .user-name {
      font-weight: 700;
      font-size: 0.9rem;
      color: #111827;
      margin-bottom: 2px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .user-role {
      font-size: 0.75rem;
      color: #6b7280;
      font-weight: 600;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .nav-list {
      padding: 20px 12px 12px 12px;
    }

    .nav-list .mat-mdc-list-item {
      color: #6b7280;
      margin: 0 0 4px 0;
      border-radius: 8px;
      transition: all 0.2s ease;
      font-weight: 500;
      height: 44px;
      border: none;
    }

    .nav-list .mat-mdc-list-item:hover {
      background: linear-gradient(135deg, #f3f4f6 0%, #e5e7eb 100%);
      color: #374151;
      transform: translateX(2px);
    }

    .nav-list .mat-mdc-list-item.active-link {
      background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%);
      color: white;
      box-shadow: 0 2px 4px rgba(99, 102, 241, 0.2);
      transform: translateX(2px);
    }

    .nav-list .mat-mdc-list-item.active-link .mat-icon {
      color: white;
    }

    .nav-list .mat-mdc-list-item .mat-icon {
      color: inherit;
    }

    .logout-button {
      color: #ef4444 !important;
      margin-top: 20px;
      border-top: none;
      padding-top: 20px;
      position: relative;
    }

    .logout-button::before {
      content: '';
      position: absolute;
      top: 0;
      left: 16px;
      right: 16px;
      height: 1px;
      background: linear-gradient(90deg, transparent 0%, #e5e7eb 50%, transparent 100%);
    }

    .logout-button:hover {
      background: linear-gradient(135deg, #fef2f2 0%, #fee2e2 100%) !important;
      color: #dc2626 !important;
      transform: translateX(2px);
    }

    .toolbar {
      background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%);
      color: #1f2937;
      border-bottom: 1px solid #f3f4f6;
      box-shadow: none;
      z-index: 10;
      height: 64px;
    }

    .menu-button {
      margin-right: 16px;
      color: #6b7280;
      border-radius: 8px;
      transition: all 0.2s ease;
    }

    .menu-button:hover {
      background: linear-gradient(135deg, #f3f4f6 0%, #e5e7eb 100%);
      color: #374151;
    }

    .toolbar-title {
      font-size: 1.25rem;
      font-weight: 600;
      background: linear-gradient(135deg, #1f2937 0%, #374151 100%);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
    }

    .toolbar-spacer {
      flex: 1;
    }

    .toolbar button[mat-icon-button] {
      color: #6b7280;
      border-radius: 8px;
      transition: all 0.2s ease;
    }

    .toolbar button[mat-icon-button]:hover {
      background: linear-gradient(135deg, #f3f4f6 0%, #e5e7eb 100%);
      color: #374151;
    }

    .main-content {
      padding: 0;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      min-height: calc(100vh - 64px);
      overflow-y: auto;
    }

    .user-menu-header {
      padding: 20px;
      background: linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%);
      border-bottom: none;
    }

    .user-menu-info {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .user-menu-name {
      font-weight: 700;
      font-size: 0.9rem;
      color: #111827;
      margin: 0;
    }

    .user-menu-email {
      font-size: 0.75rem;
      color: #6b7280;
      font-weight: 500;
      margin: 0;
    }

    .mat-mdc-menu-panel {
      border-radius: 12px !important;
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06) !important;
      border: none !important;
      overflow: hidden !important;
      background: #ffffff !important;
    }

    .mat-mdc-menu-item {
      font-size: 0.875rem !important;
      color: #374151 !important;
      padding: 12px 16px !important;
      font-weight: 500 !important;
      transition: all 0.2s ease !important;
    }

    .mat-mdc-menu-item:hover {
      background: linear-gradient(135deg, #f3f4f6 0%, #e5e7eb 100%) !important;
      color: #111827 !important;
    }

    .mat-mdc-menu-item .mat-icon {
      color: #6b7280 !important;
      margin-right: 12px !important;
    }

    @media (max-width: 768px) {
      .sidenav {
        width: 100%;
        max-width: 300px;
      }

      .toolbar {
        height: 56px;
      }
      
      .toolbar-title {
        font-size: 1.125rem;
      }

      .logo-text {
        font-size: 1.25rem;
      }

      .sidenav-header {
        padding: 20px 16px;
      }

      .nav-list {
        padding: 16px 8px 8px 8px;
      }

      .main-content {
        min-height: calc(100vh - 56px);
      }
    }

    @media (max-width: 480px) {
      .sidenav-header {
        padding: 20px 16px;
      }

      .logo {
        margin-bottom: 20px;
      }

      .logo-icon {
        font-size: 2rem;
        width: 2rem;
        height: 2rem;
      }

      .logo-text {
        font-size: 1.25rem;
      }

      .user-info {
        padding: 16px;
      }

      .user-avatar {
        width: 40px;
        height: 40px;
      }

      .toolbar-title {
        font-size: 1.125rem;
      }

      .menu-button {
        margin-right: 12px;
      }
    }
  `]
})
export class LayoutComponent implements OnInit {
  currentUser: AuthUser | null = null;

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser.subscribe(user => {
      this.currentUser = user;
    });
  }

  get isAdmin(): boolean {
    return this.authService.isAdmin;
  }

  get isProjectManager(): boolean {
    return this.authService.isProjectManager;
  }

  hasPermission(permission: string): boolean {
    return this.authService.hasPermission(permission);
  }

  getUserRoleDisplay(): string {
    if (!this.currentUser?.roles?.length) return 'User';
    
    const roleMap: { [key: string]: string } = {
      'Administrator': 'System Admin',
      'ProjectManager': 'Project Manager',
      'TeamMember': 'Team Member',
      'Viewer': 'Viewer'
    };

    const primaryRole = this.currentUser.roles[0];
    return roleMap[primaryRole] || primaryRole;
  }

  getPageTitle(): string {
    // This could be enhanced to get the actual page title from the router
    return 'Project Management';
  }

  logout(): void {
    this.authService.logout();
  }
}
