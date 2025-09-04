import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { 
  Project, 
  Task, 
  User, 
  DashboardStats, 
  ApiResponse, 
  PaginatedResponse,
  ProjectStatus,
  TaskStatus 
} from '../models';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private projectsSubject = new BehaviorSubject<Project[]>([]);
  public projects$ = this.projectsSubject.asObservable();

  private tasksSubject = new BehaviorSubject<Task[]>([]);
  public tasks$ = this.tasksSubject.asObservable();

  private usersSubject = new BehaviorSubject<User[]>([]);
  public users$ = this.usersSubject.asObservable();

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private get headers(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders({
      'Content-Type': 'application/json',
      ...(token && { 'Authorization': `Bearer ${token}` })
    });
  }

  private getApiUrl(): string {
    // Try HTTPS first, fallback to HTTP for development
    return environment.apiUrl;
  }

  // Dashboard Stats
  getDashboardStats(): Observable<DashboardStats> {
    // For demo purposes, generate mock statistics
    return new Observable(observer => {
      setTimeout(() => {
        const stats: DashboardStats = {
          totalProjects: 15,
          activeProjects: 8,
          completedProjects: 7,
          totalTasks: 67,
          completedTasks: 45,
          overdueTasks: 3,
          totalUsers: 12,
          activeUsers: 10,
          recentProjects: this.getMockProjects().slice(0, 5),
          recentTasks: this.getMockTasks().slice(0, 5),
          upcomingDeadlines: this.getMockTasks().filter(t => 
            t.dueDate && new Date(t.dueDate) > new Date() && 
            new Date(t.dueDate) <= new Date(Date.now() + 7 * 24 * 60 * 60 * 1000)
          ).slice(0, 5)
        };
        observer.next(stats);
        observer.complete();
      }, 500);
    });
  }

  // Projects
  getProjects(): Observable<Project[]> {
    const mockProjects = this.getMockProjects();
    this.projectsSubject.next(mockProjects);
    return new Observable(observer => {
      setTimeout(() => {
        observer.next(mockProjects);
        observer.complete();
      }, 300);
    });
  }

  getProject(id: number): Observable<Project> {
    const project = this.getMockProjects().find(p => p.id === id);
    return new Observable(observer => {
      setTimeout(() => {
        if (project) {
          observer.next(project);
        } else {
          observer.error(new Error('Project not found'));
        }
        observer.complete();
      }, 300);
    });
  }

  createProject(project: Partial<Project>): Observable<Project> {
    return new Observable(observer => {
      setTimeout(() => {
        const newProject: Project = {
          id: Date.now(),
          name: project.name || '',
          description: project.description,
          status: project.status || ProjectStatus.Planning,
          priority: project.priority || 'Medium' as any,
          startDate: project.startDate,
          endDate: project.endDate,
          managerId: project.managerId || this.authService.currentUserValue?.id || 1,
          createdAt: new Date(),
          updatedAt: new Date(),
          tasks: [],
          documents: []
        };
        
        const currentProjects = this.projectsSubject.value;
        this.projectsSubject.next([...currentProjects, newProject]);
        
        observer.next(newProject);
        observer.complete();
      }, 500);
    });
  }

  updateProject(id: number, project: Partial<Project>): Observable<Project> {
    return new Observable(observer => {
      setTimeout(() => {
        const currentProjects = this.projectsSubject.value;
        const index = currentProjects.findIndex(p => p.id === id);
        
        if (index !== -1) {
          const updatedProject = { ...currentProjects[index], ...project, updatedAt: new Date() };
          currentProjects[index] = updatedProject;
          this.projectsSubject.next([...currentProjects]);
          observer.next(updatedProject);
        } else {
          observer.error(new Error('Project not found'));
        }
        observer.complete();
      }, 500);
    });
  }

  deleteProject(id: number): Observable<void> {
    return new Observable(observer => {
      setTimeout(() => {
        const currentProjects = this.projectsSubject.value.filter(p => p.id !== id);
        this.projectsSubject.next(currentProjects);
        observer.next();
        observer.complete();
      }, 300);
    });
  }

  // Tasks
  getTasks(projectId?: number): Observable<Task[]> {
    const mockTasks = this.getMockTasks();
    const filteredTasks = projectId ? mockTasks.filter(t => t.projectId === projectId) : mockTasks;
    this.tasksSubject.next(filteredTasks);
    
    return new Observable(observer => {
      setTimeout(() => {
        observer.next(filteredTasks);
        observer.complete();
      }, 300);
    });
  }

  getTask(id: number): Observable<Task> {
    const task = this.getMockTasks().find(t => t.id === id);
    return new Observable(observer => {
      setTimeout(() => {
        if (task) {
          observer.next(task);
        } else {
          observer.error(new Error('Task not found'));
        }
        observer.complete();
      }, 300);
    });
  }

  createTask(task: Partial<Task>): Observable<Task> {
    return new Observable(observer => {
      setTimeout(() => {
        const newTask: Task = {
          id: Date.now(),
          title: task.title || '',
          description: task.description,
          status: task.status || TaskStatus.New,
          priority: task.priority || 'Medium' as any,
          dueDate: task.dueDate,
          projectId: task.projectId || 0,
          assignedToId: task.assignedToId,
          createdById: this.authService.currentUserValue?.id || 1,
          createdAt: new Date(),
          updatedAt: new Date(),
          comments: [],
          assignments: []
        };
        
        const currentTasks = this.tasksSubject.value;
        this.tasksSubject.next([...currentTasks, newTask]);
        
        observer.next(newTask);
        observer.complete();
      }, 500);
    });
  }

  updateTask(id: number, task: Partial<Task>): Observable<Task> {
    return new Observable(observer => {
      setTimeout(() => {
        const currentTasks = this.tasksSubject.value;
        const index = currentTasks.findIndex(t => t.id === id);
        
        if (index !== -1) {
          const updatedTask = { ...currentTasks[index], ...task, updatedAt: new Date() };
          currentTasks[index] = updatedTask;
          this.tasksSubject.next([...currentTasks]);
          observer.next(updatedTask);
        } else {
          observer.error(new Error('Task not found'));
        }
        observer.complete();
      }, 500);
    });
  }

  deleteTask(id: number): Observable<void> {
    return new Observable(observer => {
      setTimeout(() => {
        const currentTasks = this.tasksSubject.value.filter(t => t.id !== id);
        this.tasksSubject.next(currentTasks);
        observer.next();
        observer.complete();
      }, 300);
    });
  }

  updateTaskStatus(id: number, status: TaskStatus): Observable<Task> {
    return new Observable(observer => {
      setTimeout(() => {
        const currentTasks = this.tasksSubject.value;
        const index = currentTasks.findIndex(t => t.id === id);
        
        if (index !== -1) {
          const updatedTask = { ...currentTasks[index], status, updatedAt: new Date() };
          currentTasks[index] = updatedTask;
          this.tasksSubject.next([...currentTasks]);
          observer.next(updatedTask);
        } else {
          observer.error(new Error('Task not found'));
        }
        observer.complete();
      }, 300);
    });
  }

  // Users
  getUsers(): Observable<User[]> {
    const mockUsers = this.getMockUsers();
    this.usersSubject.next(mockUsers);
    
    return new Observable(observer => {
      setTimeout(() => {
        observer.next(mockUsers);
        observer.complete();
      }, 300);
    });
  }

  getUser(id: number): Observable<User> {
    const user = this.getMockUsers().find(u => u.id === id);
    return new Observable(observer => {
      setTimeout(() => {
        if (user) {
          observer.next(user);
        } else {
          observer.error(new Error('User not found'));
        }
        observer.complete();
      }, 300);
    });
  }

  // Mock data generators
  private getMockProjects(): Project[] {
    return [
      {
        id: 1,
        name: 'E-Commerce Platform Redesign',
        description: 'Complete overhaul of the company e-commerce platform with modern UI/UX',
        status: ProjectStatus.Active,
        priority: 'High' as any,
        startDate: new Date('2024-01-15'),
        endDate: new Date('2024-06-30'),
        managerId: 2,
        createdAt: new Date('2024-01-01'),
        updatedAt: new Date('2024-02-15'),
        tasks: [],
        documents: []
      },
      {
        id: 2,
        name: 'Mobile App Development',
        description: 'Native mobile application for iOS and Android platforms',
        status: ProjectStatus.Active,
        priority: 'High' as any,
        startDate: new Date('2024-02-01'),
        endDate: new Date('2024-08-15'),
        managerId: 2,
        createdAt: new Date('2024-01-20'),
        updatedAt: new Date('2024-02-20'),
        tasks: [],
        documents: []
      },
      {
        id: 3,
        name: 'Data Analytics Dashboard',
        description: 'Business intelligence dashboard for real-time analytics',
        status: ProjectStatus.Planning,
        priority: 'Medium' as any,
        startDate: new Date('2024-03-01'),
        endDate: new Date('2024-07-31'),
        managerId: 2,
        createdAt: new Date('2024-02-10'),
        updatedAt: new Date('2024-02-25'),
        tasks: [],
        documents: []
      },
      {
        id: 4,
        name: 'API Gateway Implementation',
        description: 'Microservices API gateway with authentication and rate limiting',
        status: ProjectStatus.Completed,
        priority: 'Medium' as any,
        startDate: new Date('2023-10-01'),
        endDate: new Date('2023-12-31'),
        managerId: 2,
        createdAt: new Date('2023-09-15'),
        updatedAt: new Date('2024-01-05'),
        tasks: [],
        documents: []
      },
      {
        id: 5,
        name: 'Security Audit & Compliance',
        description: 'Comprehensive security assessment and compliance implementation',
        status: ProjectStatus.OnHold,
        priority: 'Critical' as any,
        startDate: new Date('2024-01-01'),
        endDate: new Date('2024-04-30'),
        managerId: 2,
        createdAt: new Date('2023-12-15'),
        updatedAt: new Date('2024-02-01'),
        tasks: [],
        documents: []
      }
    ];
  }

  private getMockTasks(): Task[] {
    return [
      {
        id: 1,
        title: 'Design System Architecture',
        description: 'Create comprehensive system architecture documentation',
        status: TaskStatus.Completed,
        priority: 'High' as any,
        dueDate: new Date('2024-02-15'),
        projectId: 1,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-01-15'),
        updatedAt: new Date('2024-02-10'),
        comments: [],
        assignments: []
      },
      {
        id: 2,
        title: 'Frontend Framework Selection',
        description: 'Evaluate and select appropriate frontend framework',
        status: TaskStatus.Completed,
        priority: 'High' as any,
        dueDate: new Date('2024-02-20'),
        projectId: 1,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-01-20'),
        updatedAt: new Date('2024-02-18'),
        comments: [],
        assignments: []
      },
      {
        id: 3,
        title: 'User Authentication Module',
        description: 'Implement secure user authentication and authorization',
        status: TaskStatus.InProgress,
        priority: 'Critical' as any,
        dueDate: new Date('2024-03-15'),
        projectId: 1,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-02-01'),
        updatedAt: new Date('2024-02-25'),
        comments: [],
        assignments: []
      },
      {
        id: 4,
        title: 'Payment Gateway Integration',
        description: 'Integrate multiple payment gateways with fallback options',
        status: TaskStatus.New,
        priority: 'High' as any,
        dueDate: new Date('2024-04-01'),
        projectId: 1,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-02-15'),
        updatedAt: new Date('2024-02-15'),
        comments: [],
        assignments: []
      },
      {
        id: 5,
        title: 'Mobile App UI Design',
        description: 'Create comprehensive UI designs for mobile application',
        status: TaskStatus.InProgress,
        priority: 'Medium' as any,
        dueDate: new Date('2024-03-30'),
        projectId: 2,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-02-05'),
        updatedAt: new Date('2024-02-20'),
        comments: [],
        assignments: []
      },
      {
        id: 6,
        title: 'API Development',
        description: 'Develop RESTful APIs for mobile application',
        status: TaskStatus.New,
        priority: 'High' as any,
        dueDate: new Date('2024-04-15'),
        projectId: 2,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-02-10'),
        updatedAt: new Date('2024-02-10'),
        comments: [],
        assignments: []
      },
      {
        id: 7,
        title: 'Database Schema Design',
        description: 'Design optimized database schema for analytics',
        status: TaskStatus.New,
        priority: 'Medium' as any,
        dueDate: new Date('2024-03-20'),
        projectId: 3,
        assignedToId: 3,
        createdById: 2,
        createdAt: new Date('2024-02-25'),
        updatedAt: new Date('2024-02-25'),
        comments: [],
        assignments: []
      }
    ];
  }

  private getMockUsers(): User[] {
    return [
      {
        id: 1,
        username: 'admin',
        email: 'admin@techcorp.com',
        firstName: 'System',
        lastName: 'Administrator',
        userStatus: 'Active' as any,
        createdAt: new Date('2023-01-01'),
        updatedAt: new Date('2024-02-01'),
        roles: [
          {
            id: 1,
            name: 'Administrator',
            normalizedName: 'ADMINISTRATOR',
            description: 'Full system access',
            isSystemRole: true,
            priority: 1,
            isActive: true,
            createdAt: new Date('2023-01-01'),
            updatedAt: new Date('2023-01-01'),
            permissions: []
          }
        ],
        managedProjects: []
      },
      {
        id: 2,
        username: 'projectmanager',
        email: 'pm@techcorp.com',
        firstName: 'John',
        lastName: 'Smith',
        userStatus: 'Active' as any,
        createdAt: new Date('2023-01-15'),
        updatedAt: new Date('2024-02-01'),
        roles: [
          {
            id: 2,
            name: 'ProjectManager',
            normalizedName: 'PROJECTMANAGER',
            description: 'Project management access',
            isSystemRole: true,
            priority: 2,
            isActive: true,
            createdAt: new Date('2023-01-01'),
            updatedAt: new Date('2023-01-01'),
            permissions: []
          }
        ],
        managedProjects: []
      },
      {
        id: 3,
        username: 'developer',
        email: 'dev@techcorp.com',
        firstName: 'Alice',
        lastName: 'Johnson',
        userStatus: 'Active' as any,
        createdAt: new Date('2023-02-01'),
        updatedAt: new Date('2024-02-01'),
        roles: [
          {
            id: 3,
            name: 'TeamMember',
            normalizedName: 'TEAMMEMBER',
            description: 'Team member access',
            isSystemRole: true,
            priority: 3,
            isActive: true,
            createdAt: new Date('2023-01-01'),
            updatedAt: new Date('2023-01-01'),
            permissions: []
          }
        ],
        managedProjects: []
      },
      {
        id: 4,
        username: 'viewer',
        email: 'viewer@techcorp.com',
        firstName: 'Bob',
        lastName: 'Wilson',
        userStatus: 'Active' as any,
        createdAt: new Date('2023-02-15'),
        updatedAt: new Date('2024-02-01'),
        roles: [
          {
            id: 4,
            name: 'Viewer',
            normalizedName: 'VIEWER',
            description: 'Read-only access',
            isSystemRole: true,
            priority: 4,
            isActive: true,
            createdAt: new Date('2023-01-01'),
            updatedAt: new Date('2023-01-01'),
            permissions: []
          }
        ],
        managedProjects: []
      }
    ];
  }
}
