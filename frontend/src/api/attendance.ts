import { get, post } from './http';

// GET /api/attendance/current
export const checkCurrentAttendance = () => 
  get('/api/attendance/current');

// GET /api/attendance/{sessionId}
export const hasAttended = (sessionId: string) =>
  get(`/api/attendance/${sessionId}`);

// POST /api/sessions (create new session)
export const startSession = (sectionId: number) =>
  post('/api/sessions', { 
    startTime: new Date().toISOString(),
    endTime: new Date(Date.now() + 3600000).toISOString(),
    sectionId 
  });

// GET /api/sessions (filter by active)
export const getActive = (sectionId: number) =>
  get(`/api/sessions`);

// Note: Backend doesn't have specific join endpoint, using attendance check
export const joinSession = (sessionId: number, studentNo: string) =>
  post(`/api/attendance/current`, { sessionId, studentNo });

// POST /api/sessions/{id}/cancel
export const closeSession = (sessionId: number) =>
  post(`/api/sessions/${sessionId}/cancel`, { reason: 'Session closed', userId: 'system' });

// GET /api/sessions/{id}
export const getSummary = (sessionId: number) =>
  get(`/api/sessions/${sessionId}`);

// GET /api/roster (for session roster)
export const getRoster = (sessionId: number) =>
  get(`/api/roster?sectionId=${sessionId}`);

// Note: Backend doesn't have mark attendance endpoint
export const markAttendance = (sessionId: number, studentNo: string, status: string) =>
  post(`/api/attendance/mark`, { sessionId, studentNo, status });
