import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { from, switchMap, of } from 'rxjs';
import { MsalService } from '../services/msal.service';

// Attach Azure AD access token for API calls when available
export const aadInterceptor: HttpInterceptorFn = (req, next) => {
  const msal = inject(MsalService);
  if (!msal.isEnabled()) return next(req);

  return from(msal.acquireToken()).pipe(
    switchMap(token => {
      if (!token) return next(req);
      const authReq = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
      return next(authReq);
    })
  );
};
