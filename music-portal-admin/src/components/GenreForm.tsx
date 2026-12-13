import React, { useEffect, useState } from 'react';
import type { GenreDto, GenreInputDto } from '../types/genre';

interface GenreFormProps {
  editingGenre: GenreDto | null;
  isSubmitting: boolean;
  onCreate: (dto: GenreInputDto) => void;
  onUpdate: (id: number, dto: GenreInputDto) => void;
  onCancelEdit: () => void;
}

const DEFAULT_COLOR = '#7c3aed';

const toSlug = (text: string) =>
  text
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9а-яіїєґ]+/gi, '-')
    .replace(/^-+|-+$/g, '');

export const GenreForm: React.FC<GenreFormProps> = ({
  editingGenre,
  isSubmitting,
  onCreate,
  onUpdate,
  onCancelEdit,
}) => {
  const [genreMusic, setGenreMusic] = useState('');
  const [slug, setSlug] = useState('');
  const [color, setColor] = useState(DEFAULT_COLOR);

  useEffect(() => {
    if (editingGenre) {
      setGenreMusic(editingGenre.genreMusic);
      setSlug(editingGenre.slug);
      setColor(editingGenre.color || DEFAULT_COLOR);
    } else {
      setGenreMusic('');
      setSlug('');
      setColor(DEFAULT_COLOR);
    }
  }, [editingGenre]);

  const handleNameChange = (value: string) => {
    setGenreMusic(value);
    if (!editingGenre && (!slug || slug === toSlug(genreMusic))) {
      setSlug(toSlug(value));
    }
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    const cleanName = genreMusic.trim();
    const cleanSlug = slug.trim();
    if (!cleanName || !cleanSlug) return;

    const payload: GenreInputDto = {
      genreMusic: cleanName,
      slug: cleanSlug,
      color: color || DEFAULT_COLOR,
    };

    if (editingGenre) {
      onUpdate(editingGenre.id, payload);
    } else {
      onCreate(payload);
      setGenreMusic('');
      setSlug('');
      setColor(DEFAULT_COLOR);
    }
  };

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>{editingGenre ? `Редагувати жанр #${editingGenre.id}` : 'Новий жанр'}</h2>

      <div className="form-row">
        <input
          type="text"
          placeholder="Назва жанру (GenreMusic)"
          value={genreMusic}
          onChange={(e) => handleNameChange(e.target.value)}
          disabled={isSubmitting}
          className="input"
          required
        />

        <input
          type="text"
          placeholder="Slug (напр. rock-music)"
          value={slug}
          onChange={(e) => setSlug(e.target.value)}
          disabled={isSubmitting}
          className="input"
          required
        />

        <label className="color-picker">
          <span>Колір:</span>
          <input
            type="color"
            value={color}
            onChange={(e) => setColor(e.target.value)}
            disabled={isSubmitting}
          />
        </label>

        <button
          type="submit"
          disabled={isSubmitting || !genreMusic.trim() || !slug.trim()}
          className="btn-primary"
        >
          {isSubmitting ? 'Збереження...' : editingGenre ? 'Зберегти' : 'Додати'}
        </button>

        {editingGenre && (
          <button
            type="button"
            onClick={onCancelEdit}
            disabled={isSubmitting}
            className="btn-secondary"
          >
            Скасувати
          </button>
        )}
      </div>
    </form>
  );
};
