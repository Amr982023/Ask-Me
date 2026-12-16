import { api } from "./client";
import type { RegisterResultDto } from "../types";

export interface AuthResult {
  token: string;
  expiresAtUtc: string;
  userId: string;
  username: string;
  role: string;
}

export interface ChangePasswordPayload {
  currentPassword?: string;
  newPassword: string;
  code: string;
}

// Mirrors AuthController (api/auth/*).
export const authApi = {
  async register(username: string, email: string, password: string, displayName: string): Promise<RegisterResultDto> {
    const { data } = await api.post<RegisterResultDto>("/auth/register", { username, email, password, displayName });
    return data;
  },

  async verifyEmail(email: string, code: string): Promise<AuthResult> {
    const { data } = await api.post<AuthResult>("/auth/verify-email", { email, code });
    return data;
  },

  async resendVerification(email: string): Promise<void> {
    await api.post("/auth/resend-verification", { email });
  },

  async login(email: string, password: string): Promise<AuthResult> {
    const { data } = await api.post<AuthResult>("/auth/login", { email, password });
    return data;
  },

  async loginWithGoogle(idToken: string): Promise<AuthResult> {
    const { data } = await api.post<AuthResult>("/auth/google", { idToken });
    return data;
  },

  async loginWithFacebook(accessToken: string): Promise<AuthResult> {
    const { data } = await api.post<AuthResult>("/auth/facebook", { accessToken });
    return data;
  },

  async forgotPassword(email: string): Promise<void> {
    await api.post("/auth/forgot-password", { email });
  },

  async resetPassword(email: string, code: string, newPassword: string): Promise<void> {
    await api.post("/auth/reset-password", { email, code, newPassword });
  },

  async requestPasswordChangeOtp(): Promise<void> {
    await api.post("/auth/request-password-change-otp");
  },

  async changePassword(payload: ChangePasswordPayload): Promise<void> {
    await api.post("/auth/change-password", payload);
  },
};
