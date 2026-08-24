import { apiClient } from './client';
import { ProjectReportRow } from '../types';

export const fetchProjectReport = async (year: number, month: number): Promise<ProjectReportRow[]> => {
  const response = await apiClient.get(`/api/reports/projects?year=${year}&month=${month}`);
  return response.data;
};