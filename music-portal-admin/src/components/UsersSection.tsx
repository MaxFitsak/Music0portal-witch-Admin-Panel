import React, { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { usersApi } from '../api/userApi';

export const UsersSection: React.FC = () => {
  const queryClient = useQueryClient();
  const [busyId, setBusyId] = useState<number | null>(null);
  const [infoMsg, setInfoMsg] = useState<string | null>(null);

  const { data: users = [], isLoading, isError, error } = useQuery({
    queryKey: ['users'],
    queryFn: usersApi.getAll,
  });

  const invalidate = () => queryClient.invalidateQueries({ queryKey: ['users'] });

  const approveMutation = useMutation({
    mutationFn: (id: number) => {
      setBusyId(id);
      setInfoMsg(null);
      return usersApi.approveMusician(id);
    },
    onSuccess: (res) => {
      setInfoMsg(res?.message || 'Заявку схвалено.');
      invalidate();
    },
    onSettled: () => setBusyId(null),
  });

  const rejectMutation = useMutation({
    mutationFn: (id: number) => {
      setBusyId(id);
      setInfoMsg(null);
      return usersApi.rejectMusician(id);
    },
    onSuccess: (res) => {
      setInfoMsg(res?.message || 'Заявку відхилено.');
      invalidate();
    },
    onSettled: () => setBusyId(null),
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => {
      setBusyId(id);
      setInfoMsg(null);
      return usersApi.remove(id);
    },
    onSuccess: () => {
      setInfoMsg('Користувача видалено.');
      invalidate();
    },
    onSettled: () => setBusyId(null),
  });

  const actionError =
    approveMutation.error || rejectMutation.error || deleteMutation.error;

  if (isLoading) return <div className="alert">Завантаження користувачів...</div>;
  if (isError) {
    return (
      <div className="alert error">
        {error instanceof Error ? error.message : 'Не вдалося завантажити користувачів'}
      </div>
    );
  }

  return (
    <div className="card">
      <h2>Користувачі ({users.length})</h2>

      {infoMsg && <div className="alert">{infoMsg}</div>}
      {actionError && (
        <div className="alert error">
          {actionError instanceof Error ? actionError.message : 'Помилка запиту'}
        </div>
      )}

      {users.length === 0 ? (
        <p className="muted">Користувачів немає.</p>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Ім’я / Нік</th>
              <th>Email</th>
              <th>Роль</th>
              <th>Заявка музиканта</th>
              <th className="actions-col-wide">Дії</th>
            </tr>
          </thead>
          <tbody>
            {users.map((u) => {
              const isBusy = busyId === u.id;
              return (
                <tr key={u.id}>
                  <td>{u.id}</td>
                  <td>
                    <div><strong>{u.nickname || `${u.firstName} ${u.lastName}`.trim()}</strong></div>
                    <div className="muted-sm">{u.firstName} {u.lastName}</div>
                  </td>
                  <td>{u.email}</td>
                  <td><code>{String(u.role)}</code></td>
                  <td>{u.isPendingMusician ? 'Очікує' : '—'}</td>
                  <td className="actions-cell">
                    <button
                      type="button"
                      onClick={() => approveMutation.mutate(u.id)}
                      disabled={isBusy}
                      className="btn-approve"
                    >
                      Схвалити
                    </button>
                    <button
                      type="button"
                      onClick={() => rejectMutation.mutate(u.id)}
                      disabled={isBusy}
                      className="btn-secondary"
                    >
                      Відхилити
                    </button>
                    <button
                      type="button"
                      onClick={() => deleteMutation.mutate(u.id)}
                      disabled={isBusy}
                      className="btn-delete"
                    >
                      Видалити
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
