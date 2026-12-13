import React, { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { genresApi } from '../api/genresApi';
import type { GenreDto, GenreInputDto } from '../types/genre';
import { GenreForm } from './GenreForm';
import { GenreList } from './GenreList';

export const GenresSection: React.FC = () => {
  const queryClient = useQueryClient();
  const [editingGenre, setEditingGenre] = useState<GenreDto | null>(null);
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const { data: genres = [], isLoading, isError, error } = useQuery({
    queryKey: ['genres'],
    queryFn: genresApi.getAll,
  });

  const createMutation = useMutation({
    mutationFn: (dto: GenreInputDto) => genresApi.create(dto),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['genres'] });
    },
  });

  const updateMutation = useMutation({
    mutationFn: ({ id, dto }: { id: number; dto: GenreInputDto }) =>
      genresApi.update(id, dto),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['genres'] });
      setEditingGenre(null);
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => {
      setDeletingId(id);
      return genresApi.remove(id);
    },
    onSettled: () => setDeletingId(null),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['genres'] });
      if (editingGenre?.id === deletingId) {
        setEditingGenre(null);
      }
    },
  });

  const actionError =
    createMutation.error || updateMutation.error || deleteMutation.error;

  return (
    <>
      <GenreForm
        editingGenre={editingGenre}
        isSubmitting={createMutation.isPending || updateMutation.isPending}
        onCreate={(dto) => createMutation.mutate(dto)}
        onUpdate={(id, dto) => updateMutation.mutate({ id, dto })}
        onCancelEdit={() => setEditingGenre(null)}
      />

      {actionError && (
        <div className="alert error">
          {actionError instanceof Error ? actionError.message : 'Помилка операції'}
        </div>
      )}

      {isLoading && <div className="alert">Завантаження жанрів...</div>}

      {isError && (
        <div className="alert error">
          {error instanceof Error ? error.message : 'Не вдалося завантажити жанри'}
        </div>
      )}

      {!isLoading && !isError && (
        <GenreList
          genres={genres}
          deletingId={deletingId}
          onEdit={(genre) => setEditingGenre(genre)}
          onDelete={(id) => deleteMutation.mutate(id)}
        />
      )}
    </>
  );
};
