import React from 'react';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';
import { useTimeEntriesStore } from '../store/timeEntriesStore';
import { TimeEntry, Employee, Project } from '../types';

interface FormValues {
  employeeId: string;
  projectId: string;
  date: string;
  hours: number;
  comment?: string;
}

const schema = yup.object({
  employeeId: yup.string().required('Выберите сотрудника'),
  projectId: yup.string().required('Выберите проект'),
  date: yup.string().required('Укажите дату'),
  hours: yup.number()
    .typeError('Укажите часы')
    .required('Укажите часы')
    .positive('Часы должны быть положительными')
    .max(24, 'Не более 24 часов')
    .test('is-half', 'Часы должны быть кратны 0.5', value => value == null || value % 0.5 === 0),
  comment: yup.string(),
});

interface Props {
  onClose: () => void;
  entry?: TimeEntry;
  employees: Employee[];
  projects: Project[];
}

const TimeEntryFormModal: React.FC<Props> = ({ onClose, entry, employees, projects }) => {
  const { add, update } = useTimeEntriesStore();
  const { register, handleSubmit, formState: { errors, isSubmitting }, setError } = useForm<FormValues>({
    resolver: yupResolver(schema),
    defaultValues: entry ? {
      employeeId: entry.employeeId,
      projectId: entry.projectId,
      date: entry.date,
      hours: entry.hours,
      comment: entry.comment || '',
    } : {
      employeeId: '',
      projectId: '',
      date: new Date().toISOString().split('T')[0],
      hours: 0,
      comment: '',
    },
  });

  const onSubmit = async (data: FormValues) => {
    const payload = {
      employeeId: data.employeeId,
      projectId: data.projectId,
      date: data.date, // уже YYYY-MM-DD
      hours: data.hours,
      comment: data.comment,
    };
    try {
      if (entry) {
        await update(entry.id, { ...payload, version: entry.version });
      } else {
        await add(payload);
      }
      onClose();
    } catch (err: any) {
      // Показываем ошибку в форме
      setError('root', { message: err.message || 'Ошибка сохранения' });
    }
  };

  return (
    <div style={{ position: 'fixed', top: 0, left: 0, right: 0, bottom: 0, background: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center' }}>
      <div style={{ background: 'white', padding: '20px', maxWidth: '500px', width: '100%' }}>
        <h3>{entry ? 'Редактировать' : 'Добавить'} запись</h3>
        <form onSubmit={handleSubmit(onSubmit)}>
          <div style={{ marginBottom: '10px' }}>
            <label>Сотрудник</label>
            <select {...register('employeeId')}>
              <option value="">Выберите</option>
              {employees.map(emp => <option key={emp.id} value={emp.id}>{emp.name}</option>)}
            </select>
            {errors.employeeId && <span style={{ color: 'red' }}>{errors.employeeId.message}</span>}
          </div>
          <div style={{ marginBottom: '10px' }}>
            <label>Проект</label>
            <select {...register('projectId')}>
              <option value="">Выберите</option>
              {projects.map(proj => <option key={proj.id} value={proj.id}>{proj.name}</option>)}
            </select>
            {errors.projectId && <span style={{ color: 'red' }}>{errors.projectId.message}</span>}
          </div>
          <div style={{ marginBottom: '10px' }}>
            <label>Дата</label>
            <input type="date" {...register('date')} />
            {errors.date && <span style={{ color: 'red' }}>{errors.date.message}</span>}
          </div>
          <div style={{ marginBottom: '10px' }}>
            <label>Часы</label>
            <input type="number" step="0.5" {...register('hours')} />
            {errors.hours && <span style={{ color: 'red' }}>{errors.hours.message}</span>}
          </div>
          <div style={{ marginBottom: '10px' }}>
            <label>Комментарий</label>
            <input {...register('comment')} />
          </div>
          {errors.root && <div style={{ color: 'red', marginBottom: '10px' }}>{errors.root.message}</div>}
          <div style={{ display: 'flex', gap: '10px' }}>
            <button type="submit" disabled={isSubmitting}>Сохранить</button>
            <button type="button" onClick={onClose}>Отмена</button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default TimeEntryFormModal;