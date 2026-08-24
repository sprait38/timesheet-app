import { create } from 'zustand';
import { Project } from '../types';
import * as api from '../api/projects';

interface ProjectsState {
  projects: Project[];
  loading: boolean;
  error: string | null;
  fetch: () => Promise<void>;
}

export const useProjectsStore = create<ProjectsState>((set) => ({
  projects: [],
  loading: false,
  error: null,
  fetch: async () => {
    set({ loading: true, error: null });
    try {
      const data = await api.fetchProjects();
      set({ projects: data, loading: false });
    } catch (err: any) {
      set({ error: err.message, loading: false });
    }
  },
}));