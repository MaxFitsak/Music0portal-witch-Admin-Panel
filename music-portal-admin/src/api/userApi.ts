import { apiClient } from './client';
import type { UserAdminDto } from '../types/user';

export interface MessageResponse {
  message?: string;
}

export const usersApi = {
  getAll: async (): Promise<UserAdminDto[]> => {
    const { data } = await apiClient.get<UserAdminDto[]>('/User');
    return data;
  },

  getById: async (id: number): Promise<UserAdminDto> => {
    const { data } = await apiClient.get<UserAdminDto>(`/User/${id}`);
    return data;
  },

  remove: async (id: number): Promise<void> => {
    await apiClient.delete(`/User/${id}`);
  },

  approveMusician: async (id: number): Promise<MessageResponse> => {
    const { data } = await apiClient.post<MessageResponse>(`/User/${id}/approve-musician`);
    return data;
  },

  rejectMusician: async (id: number): Promise<MessageResponse> => {
    const { data } = await apiClient.post<MessageResponse>(`/User/${id}/reject-musician`);
    return data;
  },
};
