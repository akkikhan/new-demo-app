import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { HasPermissionDirective } from '../../directives/has-permission.directive';
import { HasRoleDirective } from '../../directives/has-role.directive';

@Component({
  standalone: true,
  selector: 'app-shell',
  imports: [CommonModule, RouterLink, RouterOutlet, HasPermissionDirective, HasRoleDirective],
  template: `
  <nav class="shell-nav" *ngIf="auth.isAuthenticated()">
    <div class="left">
      <a routerLink="/dashboard" class="brand">ClaimDesk</a>
      <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
      <a routerLink="/claims" routerLinkActive="active">Claims</a>
      <a routerLink="/claims/queue" routerLinkActive="active" *appHasPermission="'claims.view'">Triage</a>
      <a routerLink="/admin/users" routerLinkActive="active" *appHasRole="'Administrator'">Admin</a>
    </div>
    <div class="right">
      <span>Welcome, {{ auth.getCurrentUser()?.name }}</span>
      <button (click)="logout()">Logout</button>
    </div>
  </nav>
  <main class="container page-body">
    <router-outlet></router-outlet>
  </main>
  `,
  styles: [`
    .shell-nav{display:flex;justify-content:space-between;align-items:center;padding:10px 16px;border-bottom:1px solid #eee;background:#fff;}
    .shell-nav .left a{margin-right:12px;text-decoration:none;color:#333}
    .shell-nav .left .brand{font-weight:600}
    .shell-nav .right{display:flex;gap:10px;align-items:center}
    .shell-nav button{padding:6px 10px}
  `]
})
export class AppShellComponent {
  constructor(public auth: AuthService) {}

  hasRole(role: string) {
    return this.auth.getCurrentUser()?.roles?.includes(role);
  }
  isAdjusterOrAdmin() {
    const roles = this.auth.getCurrentUser()?.roles || [];
    return roles.includes('Administrator') || roles.includes('Claims Adjuster');
  }
  logout() {
    this.auth.logout();
    // hard redirect to login to clear shell quickly
    window.location.href = '/login';
  }
}
