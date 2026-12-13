import { apiClient } from './client';
import type { TrackDto } from '../types/track';

export const tracksApi = {
  getAll: async (): Promise<TrackDto[]> => {
    const { data } = await apiClient.get<TrackDto[]>('/Track');
    return data;
  },

  getById: async (id: number): Promise<TrackDto> => {
    const { data } = await apiClient.get<TrackDto>(`/Track/${id}`);
    return data;
  },

  remove: async (id: number): Promise<void> => {
    await apiClient.delete(`/Track/${id}`);
  },
};
