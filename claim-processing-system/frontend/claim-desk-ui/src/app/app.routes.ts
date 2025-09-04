import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { authGuard } from './guards/auth.guard';
import { permissionGuard } from './guards/permission.guard';
import { ClaimsListComponent } from './components/claims/claims-list.component';
import { ClaimDetailComponent } from './components/claims/claim-detail.component';
import { AdminUsersComponent } from './components/admin/admin-users.component';
import { AppShellComponent } from './components/app-shell/app-shell.component';
import { ClaimsQueueComponent } from './components/claims/claims-queue.component';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  {
    path: '',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      { path: 'dashboard', component: DashboardComponent },
      { path: 'claims', component: ClaimsListComponent, canActivate: [permissionGuard], data: { permissions: ['claims.view','claims.create'] } },
      { path: 'claims/queue', component: ClaimsQueueComponent, canActivate: [permissionGuard], data: { permissions: ['claims.view'] } },
      { path: 'claims/:id', component: ClaimDetailComponent, canActivate: [permissionGuard], data: { permissions: ['claims.view'] } },
      { path: 'admin/users', component: AdminUsersComponent, canActivate: [permissionGuard], data: { permissions: ['rbac.users.view'], roles: ['Administrator'] } },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
    ]
  },
  { path: '**', redirectTo: '/login' }
];
