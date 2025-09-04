import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();
  
  console.log('Auth Interceptor called for URL:', req.url);
  console.log('Token from localStorage:', token);
  
  if (token) {
    const authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    console.log('Request cloned with Authorization header:', authReq.headers.get('Authorization'));
    return next(authReq);
  }
  
  console.log('No token found, proceeding without Authorization header');
  return next(req);
};
