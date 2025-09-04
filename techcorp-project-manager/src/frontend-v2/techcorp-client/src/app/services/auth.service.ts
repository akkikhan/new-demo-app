import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { map, catchError, tap } from 'rxjs/operators';
import { JwtHelperService } from '@auth0/angular-jwt';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { AuthUser, LoginRequest, LoginResponse, User } from '../models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject: BehaviorSubject<AuthUser | null>;
  public currentUser: Observable<AuthUser | null>;
  private jwtHelper = new JwtHelperService();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    const user = this.getUserFromStorage();
    this.currentUserSubject = new BehaviorSubject<AuthUser | null>(user);
    this.currentUser = this.currentUserSubject.asObservable();
  }

  public get currentUserValue(): AuthUser | null {
    return this.currentUserSubject.value;
  }

  public get isAuthenticated(): boolean {
    const token = this.getToken();
    return token ? !this.jwtHelper.isTokenExpired(token) : false;
  }

  public get isAdmin(): boolean {
    const user = this.currentUserValue;
    return user ? user.roles.includes('Administrator') : false;
  }

  public get isProjectManager(): boolean {
    const user = this.currentUserValue;
    return user ? user.roles.includes('ProjectManager') || user.roles.includes('Administrator') : false;
  }

  public hasPermission(permission: string): boolean {
    const user = this.currentUserValue;
    return user ? user.permissions.includes(permission) : false;
  }

  public hasRole(role: string): boolean {
    const user = this.currentUserValue;
    return user ? user.roles.includes(role) : false;
  }

  public hasAnyRole(roles: string[]): boolean {
    const user = this.currentUserValue;
    return user ? roles.some(role => user.roles.includes(role)) : false;
  }

  // For demo purposes, we'll use a mock login
  login(request: LoginRequest): Observable<LoginResponse> {
    if (!environment.auth.enabled) {
      return this.mockLogin(request);
    }

    return this.http.post<LoginResponse>(`${environment.apiUrl}/auth/login`, request)
      .pipe(
        tap(response => {
          this.setSession(response);
        }),
        catchError(this.handleError)
      );
  }

  // Mock login for demo purposes
  private mockLogin(request: LoginRequest): Observable<LoginResponse> {
    return new Observable(observer => {
      // Simulate API delay
      setTimeout(() => {
        let mockUser: AuthUser;
        let token: string;

        // Demo users with different roles
        switch (request.username.toLowerCase()) {
          case 'admin':
            mockUser = {
              id: 1,
              username: 'admin',
              email: 'admin@techcorp.com',
              firstName: 'System',
              lastName: 'Administrator',
              roles: ['Administrator'],
              permissions: ['*'] // All permissions
            };
            token = this.generateMockToken(mockUser);
            break;

          case 'pm':
          case 'projectmanager':
            mockUser = {
              id: 2,
              username: 'projectmanager',
              email: 'pm@techcorp.com',
              firstName: 'John',
              lastName: 'Smith',
              roles: ['ProjectManager'],
              permissions: ['project.create', 'project.edit', 'project.view', 'task.create', 'task.edit', 'task.view', 'user.view']
            };
            token = this.generateMockToken(mockUser);
            break;

          case 'developer':
          case 'dev':
            mockUser = {
              id: 3,
              username: 'developer',
              email: 'dev@techcorp.com',
              firstName: 'Alice',
              lastName: 'Johnson',
              roles: ['TeamMember'],
              permissions: ['task.view', 'task.edit', 'project.view']
            };
            token = this.generateMockToken(mockUser);
            break;

          case 'viewer':
            mockUser = {
              id: 4,
              username: 'viewer',
              email: 'viewer@techcorp.com',
              firstName: 'Bob',
              lastName: 'Wilson',
              roles: ['Viewer'],
              permissions: ['project.view', 'task.view']
            };
            token = this.generateMockToken(mockUser);
            break;

          default:
            observer.error({ error: { message: 'Invalid username or password' } });
            return;
        }

        const response: LoginResponse = {
          token,
          user: mockUser as any,
          expiresAt: new Date(Date.now() + 8 * 60 * 60 * 1000) // 8 hours
        };

        this.setSession(response);
        observer.next(response);
        observer.complete();
      }, 1000);
    });
  }

  private generateMockToken(user: AuthUser): string {
    // This is a mock token for demo purposes
    const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
    const payload = btoa(JSON.stringify({
      sub: user.id.toString(),
      username: user.username,
      email: user.email,
      roles: user.roles,
      permissions: user.permissions,
      exp: Math.floor(Date.now() / 1000) + (8 * 60 * 60) // 8 hours
    }));
    const signature = btoa('mock-signature');
    return `${header}.${payload}.${signature}`;
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    localStorage.removeItem('expiresAt');
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  private setSession(authResult: LoginResponse): void {
    localStorage.setItem('token', authResult.token);
    localStorage.setItem('user', JSON.stringify(authResult.user));
    localStorage.setItem('expiresAt', authResult.expiresAt.toString());
    
    const authUser: AuthUser = {
      id: authResult.user.id,
      username: authResult.user.username,
      email: authResult.user.email,
      firstName: authResult.user.firstName,
      lastName: authResult.user.lastName,
      roles: authResult.user.roles.map(r => r.name || r as any),
      permissions: this.extractPermissions(authResult.user.roles)
    };
    
    this.currentUserSubject.next(authUser);
  }

  private extractPermissions(roles: any[]): string[] {
    const permissions: string[] = [];
    if (roles) {
      roles.forEach(role => {
        if (role.permissions) {
          role.permissions.forEach((permission: any) => {
            if (!permissions.includes(permission.name || permission)) {
              permissions.push(permission.name || permission);
            }
          });
        }
      });
    }
    return permissions;
  }

  private getUserFromStorage(): AuthUser | null {
    const token = this.getToken();
    if (token && !this.jwtHelper.isTokenExpired(token)) {
      const userStr = localStorage.getItem('user');
      if (userStr) {
        try {
          const user = JSON.parse(userStr);
          return {
            id: user.id,
            username: user.username,
            email: user.email,
            firstName: user.firstName,
            lastName: user.lastName,
            roles: user.roles?.map((r: any) => r.name || r) || [],
            permissions: this.extractPermissions(user.roles || [])
          };
        } catch {
          return null;
        }
      }
    }
    return null;
  }

  public getToken(): string | null {
    return localStorage.getItem('token');
  }

  private handleError(error: any) {
    let errorMessage = 'An error occurred';
    if (error.error instanceof ErrorEvent) {
      errorMessage = `Error: ${error.error.message}`;
    } else {
      errorMessage = error.error?.message || `Error Code: ${error.status}\nMessage: ${error.message}`;
    }
    return throwError(() => new Error(errorMessage));
  }
}
