export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
  isAcceptedTerms: boolean;
}

export interface LoginRequest {
  email: string;
  passwordHash: string;
}

export interface LoginData {
  id: number;
  name: string;
  email: string;
  accessToken: string;
  refreshToken: string;
}
