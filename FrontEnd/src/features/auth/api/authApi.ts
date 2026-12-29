import { api } from "../../../api";
import type { ApiResponse } from "../../../types/api";
import type { LoginData, LoginRequest, RegisterRequest } from "../types";

export async function register(payload: RegisterRequest) {
  const { data } = await api.post<
    ApiResponse<{ id: number; name: string; email: string }>
  >("/register", payload);
  return data;
}

export async function login(payload: LoginRequest) {
  const { data } = await api.post<ApiResponse<LoginData>>(
    "/login",
    payload,
  );
  return data;
}
