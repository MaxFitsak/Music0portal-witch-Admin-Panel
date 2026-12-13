import { apiClient } from './client';
import type { GenreDto, GenreInputDto } from '../types/genre';

export const genresApi = {
  getAll: async (): Promise<GenreDto[]> => {
    const { data } = await apiClient.get<GenreDto[]>('/Genre');
    return data;
  },

  getById: async (id: number): Promise<GenreDto> => {
    const { data } = await apiClient.get<GenreDto>(`/Genre/${id}`);
    return data;
  },

  create: async (payload: GenreInputDto): Promise<GenreDto> => {
    const { data } = await apiClient.post<GenreDto>('/Genre', payload);
    return data;
  },

  update: async (id: number, payload: GenreInputDto): Promise<void> => {
    await apiClient.put(`/Genre/${id}`, payload);
  },

  remove: async (id: number): Promise<void> => {
    await apiClient.delete(`/Genre/${id}`);
  },
};
