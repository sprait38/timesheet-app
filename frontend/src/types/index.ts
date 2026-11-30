export interface Employee {
  id: string;
  name: string;
}

export interface Project {
  id: string;
  code: string;
  name: string;
}

export interface TimeEntry {
  id: string;
  employeeId: string;
  employeeName?: string;
  projectId: string;
  projectName?: string;
  date: string; // ISO
  hours: number;
  amount: number;
  rateApplied: number;
  isOvertime: boolean;
  comment?: string;
  version: number;
}

export interface TimeEntryFilters {
  year?: number;
  month?: number;
  employeeId?: string;
  projectId?: string;
  page?: number;
  pageSize?: number;
}

// Данные формы создания записи (сервер сам вычисляет amount, rateApplied, isOvertime)
export interface TimeEntryInput {
  employeeId: string;
  projectId: string;
  date: string;
  hours: number;
  comment?: string;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface ProjectReportRow {
  projectId: string;
  projectName: string;
  hours: number;
  amount: number;
  budget: number;
  percent: number;
  overspent: boolean;
  risk: boolean;
}