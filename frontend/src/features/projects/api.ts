import { apiClient } from "../../services/apiClient";
import type { ProjectDeadlineState, ProjectDetails, ProjectInput, ProjectInvitation, ProjectListItem, ProjectMember, ProjectRole, ProjectStatus } from "./types";

export const projectApi = {
  list: () => apiClient.get<ProjectListItem[]>("/projects"),
  details: (id: string) => apiClient.get<ProjectDetails>(`/projects/${id}`),
  create: (input: ProjectInput) => apiClient.post<ProjectDetails>("/projects", input),
  update: (id: string, input: ProjectInput) => apiClient.put<ProjectDetails>(`/projects/${id}`, input),
  remove: (id: string) => apiClient.delete<void>(`/projects/${id}`),
  members: (id: string) => apiClient.get<ProjectMember[]>(`/projects/${id}/members`),
  addMember: (id: string, publicId: string, role: Exclude<ProjectRole, "Owner">) => apiClient.post<ProjectMember>(`/projects/${id}/members`, { publicId, role }),
  invitations: (id: string) => apiClient.get<ProjectInvitation[]>(`/projects/${id}/invitations`),
  invite: (id: string, email: string, role: Exclude<ProjectRole, "Owner">) => apiClient.post<{ id: string; token: string; expiresAt: string }>(`/projects/${id}/invitations`, { email, role }),
  changeRole: (id: string, userId: string, role: Exclude<ProjectRole, "Owner">) => apiClient.put<void>(`/projects/${id}/members/${userId}/role`, { role }),
  transferOwnership: (id: string, newOwnerId: string) => apiClient.put<void>(`/projects/${id}/ownership`, { newOwnerId }),
  removeMember: (id: string, userId: string) => apiClient.delete<void>(`/projects/${id}/members/${userId}`),
  extendDeadline: (id: string, deadlineAt: string) => apiClient.put<ProjectDeadlineState>(`/projects/${id}/deadline`, { deadlineAt }),
  changeLifecycle: (id: string, status: Extract<ProjectStatus, "Active" | "Suspended" | "Archived" | "Completed">) => apiClient.put<ProjectDetails>(`/projects/${id}/lifecycle`, { status }),
  acceptInvitation: (token: string) => apiClient.post<{ projectId: string }>("/projects/invitations/accept", { token }),
  rejectInvitation: (token: string) => apiClient.post<void>("/projects/invitations/reject", { token }),
  acceptInvitationById: (id: string) => apiClient.post<{ projectId: string }>(`/projects/invitations/${id}/accept`),
  rejectInvitationById: (id: string) => apiClient.post<void>(`/projects/invitations/${id}/reject`),
};
