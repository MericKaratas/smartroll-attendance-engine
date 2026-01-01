// src/api/schedule.ts
import { get, post } from './http';

export type SessionDto = {
  id: string;
  startTime: string;
  endTime: string;
  classroom: any;
  course: any;
  cancellation: any;
  repeatingSession: any;
  attendances: any[];
};

export const fetchSessions = () => 
  get('/api/sessions') as Promise<SessionDto[]>

export const fetchSession = (sessionId: string) =>
  get(`/api/sessions/${sessionId}`) as Promise<SessionDto>

export const cancelSession = (sessionId: string, reason: string) =>
  post(`/api/sessions/${sessionId}/cancel`, { reason, userId: 'system' })

export const reactivateSession = (sessionId: string) =>
  post(`/api/sessions/${sessionId}/reactivate`, {})

// GET /api/schedule/student/{studentId}
export const fetchStudentSchedule = (studentId: number) =>
  get(`/api/schedule/student/${studentId}`);

// GET /api/schedule/teacher/{teacherId}
export const fetchTeacherSchedule = (teacherId: number) =>
  get(`/api/schedule/teacher/${teacherId}`);

// GET /api/schedule/section/{sectionId}
export const fetchSectionSchedule = (sectionId: number) =>
  get(`/api/schedule/section/${sectionId}`);
