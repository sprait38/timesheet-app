import { create } from 'zustand';
import { TimeEntry, TimeEntryFilters, PaginatedResult, TimeEntryInput } from '../types';
import * as api from '../api/timeEntries';

interface TimeEntriesState {
  entries: TimeEntry[];
  loading: boolean;
  error: string | null;
  total: number;
  page: number;
  pageSize: number;
  filters: TimeEntryFilters;
  fetch: (filters?: TimeEntryFilters) => Promise<void>;
  add: (entry: TimeEntryInput) => Promise<void>;
  update: (id: string, entry: Partial<TimeEntry> & { version: number }) => Promise<void>;
  remove: (id: string) => Promise<void>;
  setFilters: (filters: Partial<TimeEntryFilters>) => void;
  setPage: (page: number) => void;
}

export const useTimeEntriesStore = create<TimeEntriesState>((set, get) => ({
  entries: [],
  loading: false,
  error: null,
  total: 0,
  page: 1,
  pageSize: 20,
  filters: { year: new Date().getFullYear(), month: new Date().getMonth() + 1 },

  fetch: async (filters) => {
    set({ loading: true, error: null });
    try {
      const mergedFilters = { ...get().filters, ...filters, page: get().page, pageSize: get().pageSize };
      const result: PaginatedResult<TimeEntry> = await api.fetchTimeEntries(mergedFilters);
      set({ entries: result.items, total: result.totalCount, loading: false });
    } catch (err: any) {
      set({ error: err.message, loading: false });
    }
  },

  add: async (entry) => {
    set({ loading: true, error: null });
    try {
      const newEntry = await api.createTimeEntry(entry);
      set(state => ({
        entries: [newEntry, ...state.entries],
        total: state.total + 1,
        loading: false,
      }));
    } catch (err: any) {
      set({ error: err.message, loading: false });
      throw err;
    }
  },

  update: async (id, entry) => {
    set({ loading: true, error: null });
    try {
      const updated = await api.updateTimeEntry(id, entry);
      set(state => ({
        entries: state.entries.map(e => e.id === id ? updated : e),
        loading: false,
      }));
    } catch (err: any) {
      set({ error: err.message, loading: false });
      throw err;
    }
  },

  remove: async (id) => {
    set({ loading: true, error: null });
    try {
      await api.deleteTimeEntry(id);
      set(state => ({
        entries: state.entries.filter(e => e.id !== id),
        total: Math.max(0, state.total - 1),
        loading: false,
      }));
    } catch (err: any) {
      set({ error: err.message, loading: false });
      throw err;
    }
  },

  setFilters: (newFilters) => {
    set(state => ({
      filters: { ...state.filters, ...newFilters },
      page: 1,
    }));
  },

  setPage: (page) => {
    set({ page });
  },
}));