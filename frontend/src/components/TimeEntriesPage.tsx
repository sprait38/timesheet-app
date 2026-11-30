import React, { useEffect, useState } from 'react';
import { useTimeEntriesStore } from '../store/timeEntriesStore';
import { useEmployeesStore } from '../store/employeesStore';
import { useProjectsStore } from '../store/projectsStore';
import { TimeEntry, TimeEntryFilters } from '../types';
import TimeEntryFormModal from './TimeEntryFormModal';
import Notification from './Notification';

const TimeEntriesPage: React.FC = () => {
  const {
    entries,
    loading,
    error,
    total,
    page,
    pageSize,
    filters,
    fetch,
    remove,
    setFilters,
    setPage,
  } = useTimeEntriesStore();
  const { employees, fetch: fetchEmployees } = useEmployeesStore();
  const { projects, fetch: fetchProjects } = useProjectsStore();
  const [modalOpen, setModalOpen] = useState(false);
  const [editingEntry, setEditingEntry] = useState<TimeEntry | null>(null);

  useEffect(() => {
    fetchEmployees();
    fetchProjects();
  }, []);

  useEffect(() => {
    fetch();
  }, [filters, page]);

  const handleFilterChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const { name, value } = e.target;
    const numeric = name === 'year' || name === 'month';
    setFilters({
      [name]: value === '' ? undefined : numeric ? Number(value) : value,
    } as Partial<TimeEntryFilters>);
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm('Удалить запись?')) return;
    try {
      await remove(id);
    } catch (err: any) {
      alert(err.message || 'Ошибка удаления');
    }
  };

  const handleEdit = (entry: TimeEntry) => {
    setEditingEntry(entry);
    setModalOpen(true);
  };

  const handleCloseModal = () => {
    setModalOpen(false);
    setEditingEntry(null);
  };

  const totalHours = entries.reduce((sum, e) => sum + e.hours, 0);
  const totalAmount = entries.reduce((sum, e) => sum + e.amount, 0);

  return (
    <div style={{ padding: '20px' }}>
      <h2>Табель</h2>

      <div style={{ display: 'flex', gap: '10px', marginBottom: '20px', flexWrap: 'wrap' }}>
        <select name="year" value={filters.year || ''} onChange={handleFilterChange}>
          <option value="">Год</option>
          {[2025, 2026, 2027].map(y => <option key={y} value={y}>{y}</option>)}
        </select>
        <select name="month" value={filters.month || ''} onChange={handleFilterChange}>
          <option value="">Месяц</option>
          {Array.from({ length: 12 }, (_, i) => i + 1).map(m => (
            <option key={m} value={m}>{m}</option>
          ))}
        </select>
        <select name="employeeId" value={filters.employeeId || ''} onChange={handleFilterChange}>
          <option value="">Все сотрудники</option>
          {employees.map(emp => <option key={emp.id} value={emp.id}>{emp.name}</option>)}
        </select>
        <select name="projectId" value={filters.projectId || ''} onChange={handleFilterChange}>
          <option value="">Все проекты</option>
          {projects.map(proj => <option key={proj.id} value={proj.id}>{proj.name}</option>)}
        </select>
        <button onClick={() => setModalOpen(true)}>Добавить запись</button>
      </div>

      {error && <Notification message={error} type="error" onClose={() => useTimeEntriesStore.setState({ error: null })} />}
      {loading && <div>Загрузка...</div>}

      <table style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr>
            <th>Дата</th><th>Сотрудник</th><th>Проект</th><th>Часы</th><th>Ставка</th><th>Стоимость</th>
            <th>Переработка</th><th>Комментарий</th><th></th>
          </tr>
        </thead>
        <tbody>
          {entries.map(entry => (
            <tr key={entry.id}>
              <td>{entry.date}</td>
              <td>{entry.employeeName}</td>
              <td>{entry.projectName}</td>
              <td>{entry.hours}</td>
              <td>{entry.rateApplied}</td>
              <td>{entry.amount.toFixed(2)}</td>
              <td>{entry.isOvertime ? 'Да' : 'Нет'}</td>
              <td>{entry.comment}</td>
              <td>
                <button onClick={() => handleEdit(entry)}>Изменить</button>
                <button onClick={() => handleDelete(entry.id)}>Удалить</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <div style={{ marginTop: '10px' }}>
        Итого: {totalHours.toFixed(1)} ч, {totalAmount.toFixed(2)} руб.
      </div>

      <div style={{ marginTop: '10px', display: 'flex', gap: '10px' }}>
        <button disabled={page === 1} onClick={() => setPage(page - 1)}>Назад</button>
        <span>Страница {page} из {Math.ceil(total / pageSize)}</span>
        <button disabled={page >= Math.ceil(total / pageSize)} onClick={() => setPage(page + 1)}>Вперёд</button>
      </div>

      {modalOpen && (
        <TimeEntryFormModal
          onClose={handleCloseModal}
          entry={editingEntry ?? undefined}
          employees={employees}
          projects={projects}
        />
      )}
    </div>
  );
};

export default TimeEntriesPage;