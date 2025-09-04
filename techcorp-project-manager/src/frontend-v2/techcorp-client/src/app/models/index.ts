export interface User {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  userStatus: UserStatus;
  azureAdId?: string;
  azureAdTenantId?: string;
  createdAt: Date;
  updatedAt: Date;
  roles: Role[];
  managedProjects: Project[];
}

export interface Role {
  id: number;
  name: string;
  normalizedName: string;
  description?: string;
  isSystemRole: boolean;
  priority: number;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
  permissions: Permission[];
}

export interface Permission {
  id: number;
  name: string;
  normalizedName: string;
  description?: string;
  category: string;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
}

export interface Project {
  id: number;
  name: string;
  description?: string;
  status: ProjectStatus;
  priority: ProjectPriority;
  startDate?: Date;
  endDate?: Date;
  managerId: number;
  manager?: User;
  createdAt: Date;
  updatedAt: Date;
  tasks: Task[];
  documents: Document[];
}

export interface Task {
  id: number;
  title: string;
  description?: string;
  status: TaskStatus;
  priority: TaskPriority;
  dueDate?: Date;
  projectId: number;
  project?: Project;
  assignedToId?: number;
  assignedTo?: User;
  createdById: number;
  createdBy?: User;
  createdAt: Date;
  updatedAt: Date;
  comments: TaskComment[];
  assignments: TaskAssignment[];
}

export interface TaskComment {
  id: number;
  content: string;
  taskId: number;
  authorId: number;
  author?: User;
  createdAt: Date;
  updatedAt: Date;
}

export interface TaskAssignment {
  id: number;
  taskId: number;
  userId: number;
  assignedById: number;
  assignedAt: Date;
  task?: Task;
  user?: User;
  assignedBy?: User;
}

export interface Document {
  id: number;
  fileName: string;
  originalFileName: string;
  filePath: string;
  fileSize: number;
  mimeType: string;
  projectId: number;
  uploadedById: number;
  createdAt: Date;
  project?: Project;
  uploadedBy?: User;
}

export interface Notification {
  id: number;
  title: string;
  message: string;
  type: NotificationType;
  isRead: boolean;
  userId: number;
  createdAt: Date;
  user?: User;
}

export interface AuditLog {
  id: number;
  action: string;
  entityType: string;
  entityId: number;
  oldValues?: string;
  newValues?: string;
  userId: number;
  timestamp: Date;
  user?: User;
}

// Enums
export enum UserStatus {
  Active = 'Active',
  Inactive = 'Inactive',
  Pending = 'Pending',
  Suspended = 'Suspended'
}

export enum ProjectStatus {
  Planning = 'Planning',
  Active = 'Active',
  OnHold = 'OnHold',
  Completed = 'Completed',
  Cancelled = 'Cancelled'
}

export enum ProjectPriority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical'
}

export enum TaskStatus {
  New = 'New',
  InProgress = 'InProgress',
  InReview = 'InReview',
  Completed = 'Completed',
  Blocked = 'Blocked',
  Cancelled = 'Cancelled'
}

export enum TaskPriority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical'
}

export enum NotificationType {
  Info = 'Info',
  Warning = 'Warning',
  Error = 'Error',
  Success = 'Success'
}

// Response interfaces
export interface ApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
  errors?: string[];
}

export interface PaginatedResponse<T> {
  data: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

// Dashboard statistics
export interface DashboardStats {
  totalProjects: number;
  activeProjects: number;
  completedProjects: number;
  totalTasks: number;
  completedTasks: number;
  overdueTasks: number;
  totalUsers: number;
  activeUsers: number;
  recentProjects: Project[];
  recentTasks: Task[];
  upcomingDeadlines: Task[];
}

// Authentication interfaces
export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
  expiresAt: Date;
}

export interface AuthUser {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
  permissions: string[];
}
