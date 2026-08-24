import { apiClient } from './client';
import { Project } from '../types';

export const fetchProjects = async (): Promise<Project[]> => {
  const response = await apiClient.get('/api/projects');
  return response.data;
};