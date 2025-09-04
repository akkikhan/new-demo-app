import { Routes } from '@angular/router';
import { authGuard, adminGuard, projectManagerGuard, roleGuard } from './guards/auth.guards';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: '',
    loadComponent: () => import('./components/layout/layout.component').then(m => m.LayoutComponent),
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'projects',
        loadComponent: () => import('./components/projects/projects.component').then(m => m.ProjectsComponent),
        canActivate: [roleGuard(['Administrator', 'ProjectManager', 'TeamMember', 'Viewer'])]
      },
      {
        path: 'projects/new',
        loadComponent: () => import('./components/projects/project-form.component').then(m => m.ProjectFormComponent),
        canActivate: [roleGuard(['Administrator', 'ProjectManager'])]
      },
      {
        path: 'projects/:id',
        loadComponent: () => import('./components/projects/project-detail.component').then(m => m.ProjectDetailComponent),
        canActivate: [roleGuard(['Administrator', 'ProjectManager', 'TeamMember', 'Viewer'])]
      },
      {
        path: 'tasks',
        loadComponent: () => import('./components/tasks/tasks.component').then(m => m.TasksComponent),
        canActivate: [roleGuard(['Administrator', 'ProjectManager', 'TeamMember', 'Viewer'])]
      },
      {
        path: 'users',
        loadComponent: () => import('./components/users/users.component').then(m => m.UsersComponent),
        canActivate: [roleGuard(['Administrator', 'ProjectManager'])]
      },
      {
        path: 'profile',
        loadComponent: () => import('./components/profile/profile.component').then(m => m.ProfileComponent)
      },
      {
        path: 'admin',
        loadComponent: () => import('./components/admin/admin.component').then(m => m.AdminComponent),
        canActivate: [adminGuard]
      },
      {
        path: 'unauthorized',
        loadComponent: () => import('./components/unauthorized/unauthorized.component').then(m => m.UnauthorizedComponent)
      },
      {
        path: '',
        redirectTo: '/dashboard',
        pathMatch: 'full'
      }
    ]
  },
  {
    path: '**',
    redirectTo: '/dashboard'
  }
];
