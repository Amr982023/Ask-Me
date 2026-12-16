import { api } from "./client";
import type {
  AdminQuestionDto, AdminUserDto, BlockedIpDto, PagedResult, PlatformStatsDto, SecurityMetadataDto,
} from "../types";

// Mirrors AdminController (api/admin/*). Every endpoint requires the Admin role.
export const adminApi = {
  async getQuestions(page: number, pageSize: number): Promise<PagedResult<AdminQuestionDto>> {
    const { data } = await api.get<PagedResult<AdminQuestionDto>>("/admin/questions", { params: { page, pageSize } });
    return data;
  },

  async setQuestionVisibility(id: string, isVisible: boolean): Promise<void> {
    await api.patch(`/admin/questions/${id}/visibility`, null, { params: { isVisible } });
  },

  async deleteQuestion(id: string): Promise<void> {
    await api.delete(`/admin/questions/${id}`);
  },

  async getSecurityMetadata(questionId: string): Promise<SecurityMetadataDto> {
    const { data } = await api.get<SecurityMetadataDto>(`/admin/questions/${questionId}/security`);
    return data;
  },

  async getStats(): Promise<PlatformStatsDto> {
    const { data } = await api.get<PlatformStatsDto>("/admin/stats");
    return data;
  },

  async getUsers(search?: string): Promise<AdminUserDto[]> {
    const { data } = await api.get<AdminUserDto[]>("/admin/users", { params: { search: search || undefined } });
    return data;
  },

  async deleteUser(id: string): Promise<void> {
    await api.delete(`/admin/users/${id}`);
  },

  async getBlockedIps(): Promise<BlockedIpDto[]> {
    const { data } = await api.get<BlockedIpDto[]>("/admin/blocked-ips");
    return data;
  },

  async blockIp(ipAddress: string, reason?: string): Promise<void> {
    await api.post("/admin/blocked-ips", { ipAddress, reason: reason || undefined });
  },

  async unblockIp(id: string): Promise<void> {
    await api.delete(`/admin/blocked-ips/${id}`);
  },
};
