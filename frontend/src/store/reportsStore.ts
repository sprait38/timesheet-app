import { create } from 'zustand';
import * as api from '../api/reports';
import { ProjectReportRow } from '../types';

interface ReportsState {
  report: ProjectReportRow[];
  loading: boolean;
  error: string | null;
  fetchReport: (year: number, month: number) => Promise<void>;
}

export const useReportsStore = create<ReportsState>((set) => ({
  report: [],
  loading: false,
  error: null,
  fetchReport: async (year, month) => {
    set({ loading: true, error: null });
    try {
      const data = await api.fetchProjectReport(year, month);
      set({ report: data, loading: false });
    } catch (err: any) {
      set({ error: err.message, loading: false });
    }
  },
}));