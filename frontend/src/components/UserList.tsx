import { useFetch } from '../hooks/useApi';
import type { User } from '../types';

export default function UserList() {
  const { data: users, loading, error, refetch } = useFetch<User[]>('/users');

  return (
    <div className="section">
      <h2>Usuarios <span className="badge">{users?.length ?? 0}</span></h2>

      <div className="toolbar">
        <button onClick={refetch} className="btn-secondary">Recargar</button>
      </div>

      {loading && <div className="spinner">Cargando...</div>}
      {error && <div className="error">Error: {error}</div>}

      <div className="card-grid">
        {users?.map(user => (
          <div key={user.id} className="card user-card">
            <div className="card-header">
              <span className="badge">#{user.id}</span>
            </div>
            <h4>{user.name}</h4>
            <p className="username">@{user.username}</p>
            <div className="user-details">
              <span>{user.email}</span>
              <span>{user.phone}</span>
              <span>{user.website}</span>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
