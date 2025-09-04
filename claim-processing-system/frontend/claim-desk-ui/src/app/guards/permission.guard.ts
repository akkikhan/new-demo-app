import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { HttpClient } from '@angular/common/http';

export const permissionGuard: CanActivateFn = async (route: ActivatedRouteSnapshot) => {
  const auth = inject(AuthService);
  const http = inject(HttpClient);
  const router = inject(Router);

  // If not authenticated, redirect
  if (!auth.isAuthenticated()) {
    router.navigate(['/login']);
    return false;
  }

  const required: string[] = route.data?.['permissions'] || [];
  const rolesRequired: string[] = route.data?.['roles'] || [];

  let user = auth.getCurrentUser();
  // If user metadata missing (AAD flow), fetch from API
  if (!user) {
    try {
      user = await http.get<any>('http://localhost:7000/api/users/me').toPromise();
      if (user) {
        localStorage.setItem('claim-desk-user', JSON.stringify(user));
      }
    } catch {
      router.navigate(['/login']);
      return false;
    }
  }

  const perms: string[] = user?.permissions || [];
  const roles: string[] = user?.roles || [];

  const hasPerm = !required.length || required.some(p => perms?.includes(p));
  const hasRole = !rolesRequired.length || rolesRequired.some(r => roles?.includes(r));

  if (hasPerm && hasRole) return true;
  router.navigate(['/login']);
  return false;
};

