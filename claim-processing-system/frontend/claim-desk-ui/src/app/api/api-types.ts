// Auto-generated TypeScript interfaces from .NET DTOs
// This ensures frontend/backend contract alignment

export interface ClaimDto {
  id: number;
  claimNumber: string;
  title: string;
  description?: string;
  status: ClaimStatus;
  priority: ClaimPriority;
  type: ClaimType;
  amount: number;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
  createdByEmail: string;
  assignedTo?: string;
  assignedToEmail?: string;
  documentCount: number;
  commentCount: number;
}

export interface ClaimDetailDto {
  id: number;
  claimNumber: string;
  title: string;
  description?: string;
  status: ClaimStatus;
  priority: ClaimPriority;
  type: ClaimType;
  amount: number;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
  createdByEmail: string;
  assignedTo?: string;
  assignedToEmail?: string;
  documents: ClaimDocumentDto[];
  comments: ClaimCommentDto[];
}

export interface CreateClaimDto {
  title: string;
  description?: string;
  type: string;
  priority: string;
  amount: number;
  assignedTo?: string;
}

export interface UpdateClaimDto {
  title?: string;
  description?: string;
  priority?: ClaimPriority;
  amount?: number;
  assignedTo?: string;
}

export interface UpdateClaimStatusDto {
  status: ClaimStatus | 'New' | 'InReview' | 'InfoRequested';
  reasonCode?: string;
  comment?: string;
  isInternal?: boolean;
}

export interface AddClaimCommentDto {
  comment: string;
  isInternal?: boolean;
}

export interface ClaimFilterDto {
  status?: ClaimStatus;
  priority?: ClaimPriority;
  type?: ClaimType;
  assignedTo?: string;
  createdBy?: string;
  dateFrom?: string;
  dateTo?: string;
  skip?: number;
  take?: number;
}

export interface ClaimDocumentDto {
  id: number;
  claimId: number;
  fileName: string;
  filePath: string;
  uploadedAt: string;
  uploadedByUserId: number;
  uploadedByUser?: UserDto;
}

export interface ClaimCommentDto {
  id: number;
  claimId?: number;
  comment: string;
  createdAt: string;
  createdByUserId?: number;
  createdByUser?: UserDto;
  userName?: string;
  userEmail?: string;
  isInternal?: boolean;
}

// User DTOs
export interface UserDto {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  isActive: boolean;
  createdAt: string;
  roles: RoleDto[];
}

export interface CreateUserDto {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  roleIds: number[];
}

export interface UpdateUserDto {
  firstName?: string;
  lastName?: string;
  email?: string;
  isActive?: boolean;
  roleIds?: number[];
}

export interface RoleDto {
  id: number;
  name: string;
  description?: string;
  permissions: PermissionDto[];
}

export interface PermissionDto {
  id: number;
  name: string;
  description?: string;
}

// Auth DTOs
export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterDto {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface AuthResponseDto {
  token: string;
  refreshToken: string;
  user: UserDto;
  expiresAt: string;
}

export interface RefreshTokenDto {
  refreshToken: string;
}

export interface ResetPasswordDto {
  email: string;
  token: string;
  newPassword: string;
}

// Enums (matching backend exactly)
export enum ClaimStatus {
  Draft = 0,
  Submitted = 1,
  UnderReview = 2,
  Pending = 3,
  InfoRequested = 7,
  Approved = 4,
  Rejected = 5,
  Closed = 6
}

export enum ClaimPriority {
  Low = 1,
  Medium = 2,
  High = 3,
  Critical = 4
}

export enum ClaimType {
  Medical = 1,
  Dental = 2,
  Vision = 3,
  Prescription = 4,
  Other = 5
}

// API Response wrapper
export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message: string;
  errors: string[];
}

// Pagination
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
