import React from 'react';
import type { GenreDto } from '../types/genre';

interface GenreListProps {
  genres: GenreDto[];
  deletingId: number | null;
  onEdit: (genre: GenreDto) => void;
  onDelete: (id: number) => void;
}

export const GenreList: React.FC<GenreListProps> = ({
  genres,
  deletingId,
  onEdit,
  onDelete,
}) => {
  if (genres.length === 0) {
    return <p className="muted">Жанрів поки немає.</p>;
  }

  return (
    <div className="card">
      <h2>Жанри ({genres.length})</h2>
      <table className="table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Колір</th>
            <th>Назва</th>
            <th>Slug</th>
            <th className="actions-col">Дії</th>
          </tr>
        </thead>
        <tbody>
          {genres.map((genre) => (
            <tr key={genre.id}>
              <td>{genre.id}</td>
              <td>
                <span
                  className="color-dot"
                  style={{ backgroundColor: genre.color || '#7c3aed' }}
                  title={genre.color}
                />
              </td>
              <td><strong>{genre.genreMusic}</strong></td>
              <td><code>{genre.slug}</code></td>
              <td className="actions-cell">
                <button type="button" onClick={() => onEdit(genre)} className="btn-edit">
                  Змінити
                </button>
                <button
                  type="button"
                  onClick={() => onDelete(genre.id)}
                  disabled={deletingId === genre.id}
                  className="btn-delete"
                >
                  {deletingId === genre.id ? '...' : 'Видалити'}
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};
