import { apiClient } from './client';
import { Employee } from '../types';

export const fetchEmployees = async (): Promise<Employee[]> => {
  const response = await apiClient.get('/api/employees');
  return response.data;
};