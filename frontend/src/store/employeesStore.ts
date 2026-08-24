import { create } from 'zustand';
import { Employee } from '../types';
import * as api from '../api/employees';

interface EmployeesState {
  employees: Employee[];
  loading: boolean;
  error: string | null;
  fetch: () => Promise<void>;
}

export const useEmployeesStore = create<EmployeesState>((set) => ({
  employees: [],
  loading: false,
  error: null,
  fetch: async () => {
    set({ loading: true, error: null });
    try {
      const data = await api.fetchEmployees();
      set({ employees: data, loading: false });
    } catch (err: any) {
      set({ error: err.message, loading: false });
    }
  },
}));