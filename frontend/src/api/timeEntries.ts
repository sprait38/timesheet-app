import { apiClient } from './client';
import { TimeEntry, PaginatedResult, TimeEntryFilters } from '../types';

export const fetchTimeEntries = async (filters: TimeEntryFilters): Promise<PaginatedResult<TimeEntry>> => {
  const params = new URLSearchParams();
  if (filters.year !== undefined) params.append('year', String(filters.year));
  if (filters.month !== undefined) params.append('month', String(filters.month));
  if (filters.employeeId) params.append('employeeId', filters.employeeId);
  if (filters.projectId) params.append('projectId', filters.projectId);
  if (filters.page) params.append('page', String(filters.page));
  if (filters.pageSize) params.append('pageSize', String(filters.pageSize));
  const response = await apiClient.get(`/api/time-entries?${params.toString()}`);
  return response.data;
};

export const createTimeEntry = async (entry: Omit<TimeEntry, 'id' | 'version' | 'amount'>): Promise<TimeEntry> => {
  const response = await apiClient.post('/api/time-entries', entry);
  return response.data;
};

export const updateTimeEntry = async (id: string, entry: Partial<TimeEntry> & { version: number }): Promise<TimeEntry> => {
  const response = await apiClient.put(`/api/time-entries/${id}`, entry);
  return response.data;
};

export const deleteTimeEntry = async (id: string): Promise<void> => {
  await apiClient.delete(`/api/time-entries/${id}`);
};