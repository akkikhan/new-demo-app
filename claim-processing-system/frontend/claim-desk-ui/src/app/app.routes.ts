import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { authGuard } from './guards/auth.guard';
import { permissionGuard } from './guards/permission.guard';
import { ClaimsListComponent } from './components/claims/claims-list.component';
import { ClaimDetailComponent } from './components/claims/claim-detail.component';
import { AdminUsersComponent } from './components/admin/admin-users.component';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [authGuard] },
  { path: 'claims', component: ClaimsListComponent, canActivate: [authGuard, permissionGuard], data: { permissions: ['claims.view','claims.create'] } },
  { path: 'claims/:id', component: ClaimDetailComponent, canActivate: [authGuard, permissionGuard], data: { permissions: ['claims.view'] } },
  { path: 'admin/users', component: AdminUsersComponent, canActivate: [authGuard, permissionGuard], data: { permissions: ['rbac.users.view'], roles: ['Administrator'] } },
  { path: '**', redirectTo: '/login' }
];
