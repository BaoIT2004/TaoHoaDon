import axios from "axios";

const BaseURL = "https://localhost:7206/api/User";
let accessToken = "";
let currentUser: { id: number; name: string; email: string } | null = null;

export function setToken(token: string) {
  accessToken = token;
}

export function setCurrentUser(user: { id: number; name: string; email: string } | null) {
  currentUser = user;
}

export function getCurrentUser() {
  return currentUser;
}

export const api = axios.create({
  baseURL: BaseURL,
  withCredentials: true,
});

api.interceptors.request.use(function (config) {
  if (accessToken !== "") {
    config.headers.Authorization = "Bearer " + accessToken;
  }
  return config;
});

export async function refresh() {
  const response = await axios.post(
    `${BaseURL}/refresh`,
    null,
    { withCredentials: true },
  );

  setToken(response.data.data.accessToken);
  setCurrentUser({
    id: response.data.data.id,
    name: response.data.data.name,
    email: response.data.data.email,
  });
  return true;
}

api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const request = error.config as typeof error.config & {
      daThuLai?: boolean;
    };

    if (
      error.response?.status === 401 &&
      request &&
      !request.daThuLai &&
      request.url !== "/login"
    ) {
      request.daThuLai = true;
      await refresh();
      return api(request);
    }

    throw error;
  },
);
