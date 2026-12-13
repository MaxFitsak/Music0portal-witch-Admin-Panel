import React, { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { tracksApi } from '../api/trackApi';
import type { TrackDto } from '../types/track';

const getTrackLabel = (track: TrackDto) => {
  if (typeof track.title === 'string' && track.title) return track.title;
  if (typeof track.name === 'string' && track.name) return track.name;
  return `Трек #${track.id}`;
};

const getTrackMeta = (track: TrackDto) =>
  Object.entries(track)
    .filter(([k, v]) => k !== 'id' && k !== 'title' && k !== 'name' && v !== null && v !== undefined && typeof v !== 'object')
    .map(([k, v]) => `${k}: ${String(v)}`)
    .join(' • ');

export const TracksSection: React.FC = () => {
  const queryClient = useQueryClient();
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const { data: tracks = [], isLoading, isError, error } = useQuery({
    queryKey: ['tracks'],
    queryFn: tracksApi.getAll,
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => {
      setDeletingId(id);
      return tracksApi.remove(id);
    },
    onSettled: () => setDeletingId(null),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tracks'] });
    },
  });

  if (isLoading) return <div className="alert">Завантаження треків...</div>;
  if (isError) {
    return (
      <div className="alert error">
        {error instanceof Error ? error.message : 'Не вдалося завантажити треки'}
      </div>
    );
  }

  return (
    <div className="card">
      <h2>Треки ({tracks.length})</h2>
      {deleteMutation.isError && (
        <div className="alert error">
          {deleteMutation.error instanceof Error
            ? deleteMutation.error.message
            : 'Помилка видалення'}
        </div>
      )}

      {tracks.length === 0 ? (
        <p className="muted">Треків поки немає.</p>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Трек</th>
              <th className="actions-col-sm">Дії</th>
            </tr>
          </thead>
          <tbody>
            {tracks.map((track) => {
              const meta = getTrackMeta(track);
              return (
                <tr key={track.id}>
                  <td>{track.id}</td>
                  <td>
                    <div><strong>{getTrackLabel(track)}</strong></div>
                    {meta && <div className="muted-sm">{meta}</div>}
                  </td>
                  <td>
                    <button
                      type="button"
                      onClick={() => deleteMutation.mutate(track.id)}
                      disabled={deletingId === track.id}
                      className="btn-delete"
                    >
                      {deletingId === track.id ? '...' : 'Видалити'}
                    </button>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      )}
    </div>
  );
};
