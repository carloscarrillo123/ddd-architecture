import { useState } from 'react';
import { useFetch, apiPost } from '../hooks/useApi';
import type { Post, CreatePostPayload } from '../types';

export default function PostList() {
  const { data: posts, loading, error, refetch } = useFetch<Post[]>('/posts');
  const [form, setForm] = useState<CreatePostPayload>({ userId: 1, title: '', body: '' });
  const [submitting, setSubmitting] = useState(false);
  const [successMsg, setSuccessMsg] = useState('');
  const [filterUserId, setFilterUserId] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setSuccessMsg('');
    try {
      const created = await apiPost<Post>('/posts', form);
      setSuccessMsg(`Post creado con ID ${created.id} (simulado por JSONPlaceholder)`);
      setForm({ userId: 1, title: '', body: '' });
    } catch {
      setSuccessMsg('Error al crear el post');
    } finally {
      setSubmitting(false);
    }
  };

  const filtered = filterUserId
    ? posts?.filter(p => p.userId === Number(filterUserId))
    : posts;

  return (
    <div className="section">
      <h2>Posts <span className="badge">{filtered?.length ?? 0}</span></h2>

      <div className="toolbar">
        <input
          type="number"
          placeholder="Filtrar por userId"
          value={filterUserId}
          onChange={e => setFilterUserId(e.target.value)}
          min={1}
        />
        <button onClick={refetch} className="btn-secondary">Recargar</button>
      </div>

      <form className="create-form" onSubmit={handleSubmit}>
        <h3>Crear Post</h3>
        <input
          type="number"
          placeholder="userId"
          value={form.userId}
          onChange={e => setForm(f => ({ ...f, userId: Number(e.target.value) }))}
          min={1}
          required
        />
        <input
          type="text"
          placeholder="Título"
          value={form.title}
          onChange={e => setForm(f => ({ ...f, title: e.target.value }))}
          required
        />
        <textarea
          placeholder="Cuerpo del post"
          value={form.body}
          onChange={e => setForm(f => ({ ...f, body: e.target.value }))}
          required
        />
        <button type="submit" disabled={submitting} className="btn-primary">
          {submitting ? 'Creando...' : 'Crear Post'}
        </button>
        {successMsg && <p className="success-msg">{successMsg}</p>}
      </form>

      {loading && <div className="spinner">Cargando...</div>}
      {error && <div className="error">Error: {error}</div>}

      <div className="card-grid">
        {filtered?.map(post => (
          <div key={post.id} className="card">
            <div className="card-header">
              <span className="badge">#{post.id}</span>
              <span className="user-badge">user {post.userId}</span>
            </div>
            <h4>{post.title}</h4>
            <p>{post.body}</p>
          </div>
        ))}
      </div>
    </div>
  );
}
