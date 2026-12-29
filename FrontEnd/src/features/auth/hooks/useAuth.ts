import { useState } from "react";
import axios from "axios";
import { login, register } from "../api/authApi";
import type { LoginRequest, RegisterRequest } from "../types";
import type { ApiResponse } from "../../../types/api";
import { setToken, setCurrentUser } from "../../../api";

export function useAuth() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  async function registerUser(payload: RegisterRequest) {
    setIsLoading(true);
    setError(null);
    setSuccessMessage(null);
    try {
      const response = await register(payload);
      if (!response.status) {
        setError(response.errors?.[0] ?? response.message); // hiện lỗi đầu tiên không hiện message
        return;
      }
      setSuccessMessage(response.message);
    } catch (error) {
      if (
        axios.isAxiosError<ApiResponse<unknown>>(error) &&
        error.response?.data
      ) {
        const response = error.response.data;
        setError(response.errors?.[0] ?? response.message);
      } else {
        setError("Đăng kí thất bại");
      }
    } finally {
      setIsLoading(false);
    }
  }

  async function loginUser(payload: LoginRequest) {
    setIsLoading(true);
    setError(null);
    setSuccessMessage(null);
    try {
      const response = await login(payload);
      if (!response.status || !response.data) {
        setError(response.errors?.[0] ?? response.message); // hiện lỗi đầu tiên không hiện message
        return false;
      }
      setToken(response.data.accessToken);
      setCurrentUser({
        id: response.data.id,
        name: response.data.name,
        email: response.data.email,
      });
      setSuccessMessage(response.message);
      return true;
    } catch (error) {
      if (
        axios.isAxiosError<ApiResponse<unknown>>(error) &&
        error.response?.data
      ) {
        const response = error.response.data;
        setError(response.errors?.[0] ?? response.message);
      } else {
        setError("Đăng nhập thất bại");
      }
      return false;
    } finally {
      setIsLoading(false);
    }
  }

  return { isLoading, error, successMessage, registerUser, loginUser };
}
