import { User } from './user.model';

export interface Claim {
  id: string;
  claimNumber: string;
  description: string;
  amount: number;
  status: ClaimStatus;
  dateCreated: string;
  lastModified: string;
  submittedBy: string;
  assignedToUserId?: string;
  assignedToUser?: User;
  documents?: ClaimDocument[];
  comments?: ClaimComment[];
}

export interface ClaimDocument {
  id: string;
  claimId: string;
  fileName: string;
  filePath: string;
  uploadedAt: string;
  uploadedByUserId: string;
  uploadedByUser?: User;
}

export interface ClaimComment {
  id: string;
  claimId: string;
  comment: string;
  createdAt: string;
  createdByUserId: string;
  createdByUser?: User;
}

export enum ClaimStatus {
  Draft = 0,
  Submitted = 1,
  UnderReview = 2,
  Pending = 3,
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

export interface CreateClaimRequest {
  title: string;
  description?: string;
  type: string;
  priority: string;
  amount: number;
  assignedTo?: string;
}

export interface UpdateClaimRequest {
  description?: string;
  amount?: number;
  status?: ClaimStatus;
  assignedToUserId?: string;
}
