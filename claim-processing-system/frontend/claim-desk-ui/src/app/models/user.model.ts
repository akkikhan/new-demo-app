export interface User {
  id: string;
  email: string;
  name: string;
  username: string;
  firstName: string;
  lastName: string;
  azureAdObjectId?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
  roles: string[];
  permissions: string[];
}

export interface CreateUserRequest {
  email: string;
  name: string;
  username: string;
  firstName: string;
  lastName: string;
  password: string;
  isActive?: boolean;
}

export interface UpdateUserRequest {
  name?: string;
  username?: string;
  firstName?: string;
  lastName?: string;
  isActive?: boolean;
}
