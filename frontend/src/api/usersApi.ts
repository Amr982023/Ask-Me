import { api } from "./client";
import type { MeDto, PublicProfile, SearchResult } from "../types";

export interface UpdateProfilePayload {
  username: string;
  displayName: string;
  bio: string;
  aboutMe: string;
  [socialLink: string]: string;
}

// Mirrors UsersController (api/users/*).
export const usersApi = {
  async getPublicProfile(username: string): Promise<PublicProfile> {
    const { data } = await api.get<PublicProfile>(`/users/${username}`);
    return data;
  },

  async search(query: string): Promise<SearchResult[]> {
    const { data } = await api.get<SearchResult[]>("/users/search", { params: { query } });
    return data;
  },

  async getMe(): Promise<MeDto> {
    const { data } = await api.get<MeDto>("/users/me");
    return data;
  },

  async updateMe(payload: UpdateProfilePayload): Promise<void> {
    await api.put("/users/me", payload);
  },

  async uploadProfileImage(file: File): Promise<void> {
    const form = new FormData();
    form.append("file", file);
    await api.post("/users/me/profile-image", form, { headers: { "Content-Type": "multipart/form-data" } });
  },
};
