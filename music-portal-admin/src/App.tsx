import { useState } from 'react';
import { GenresSection } from './components/GenresSection';
import { TracksSection } from './components/TrackSection';
import { UsersSection } from './components/UsersSection';
import './App.css';

type Tab = 'genres' | 'tracks' | 'users';

export function App() {
  const [tab, setTab] = useState<Tab>('genres');

  return (
    <div className="container">
      <header className="header">
        <h1>Музичний портал — Адмін-панель</h1>
        <p className="muted-sm">SPA • React + TypeScript + Vite + Axios + TanStack Query</p>
      </header>

      <nav className="tabs">
        <button
          type="button"
          onClick={() => setTab('genres')}
          className={`tab ${tab === 'genres' ? 'active' : ''}`}
        >
          Жанри
        </button>
        <button
          type="button"
          onClick={() => setTab('tracks')}
          className={`tab ${tab === 'tracks' ? 'active' : ''}`}
        >
          Треки
        </button>
        <button
          type="button"
          onClick={() => setTab('users')}
          className={`tab ${tab === 'users' ? 'active' : ''}`}
        >
          Користувачі
        </button>
      </nav>

      {tab === 'genres' && <GenresSection />}
      {tab === 'tracks' && <TracksSection />}
      {tab === 'users' && <UsersSection />}
    </div>
  );
}

export default App;
