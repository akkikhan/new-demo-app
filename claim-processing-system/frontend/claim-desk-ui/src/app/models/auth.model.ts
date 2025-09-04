export interface LoginRequest {
  email: string;
  password?: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  expires: string;
  user: {
    id: string;
    name: string;
    email: string;
    isActive: boolean;
    roles: string[];
    permissions: string[];
  };
}
