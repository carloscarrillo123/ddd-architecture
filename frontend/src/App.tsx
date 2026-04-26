import { useState } from 'react';
import PostList from './components/PostList';
import UserList from './components/UserList';
import './App.css';

type Tab = 'posts' | 'users';

export default function App() {
  const [tab, setTab] = useState<Tab>('posts');

  return (
    <div className="app">
      <header className="app-header">
        <div className="header-content">
          <h1>CleanArch Demo</h1>
          <p className="subtitle">Clean Architecture + DDD + JSONPlaceholder API</p>
        </div>
        <nav className="tabs">
          <button
            className={`tab ${tab === 'posts' ? 'active' : ''}`}
            onClick={() => setTab('posts')}
          >
            Posts
          </button>
          <button
            className={`tab ${tab === 'users' ? 'active' : ''}`}
            onClick={() => setTab('users')}
          >
            Usuarios
          </button>
        </nav>
      </header>

      <main className="main-content">
        {tab === 'posts' ? <PostList /> : <UserList />}
      </main>

      <footer className="app-footer">
        <a href="http://localhost:5000/swagger" target="_blank" rel="noreferrer">
          Ver Swagger UI →
        </a>
      </footer>
    </div>
  );
}
