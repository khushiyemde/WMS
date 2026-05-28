export interface Project {
  projectId: number; projectName: string; clientId: number | null;
  clientName: string; startDate: string; endDate: string; status: string;
}
export interface CreateProject {
  projectName: string; clientId?: number; startDate?: string; endDate?: string;
}
export interface AssignEmployee { empId: number; projectId: number; }