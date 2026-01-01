import { get, post } from './http'

export type StaffDto = {
  username: string;
  name: string;
  title?: string;
  role?: string;
  office?: string;
  isAdmin: boolean;
};

export const fetchStaff = () => 
  get('/api/staff') as Promise<StaffDto[]>

export const fetchStaffMember = (staffId: string) =>
  get(`/api/staff/${staffId}`) as Promise<StaffDto>

export const generateBroadcast = (data: any) =>
  post('/api/Broadcast', data)

export const validateBroadcasts = (data: any) =>
  post('/api/Broadcast/validate', data)

// GET /api/reports/teacher/week/donut?teacherId=
export const fetchWeekStatusDonut = (teacherId: number) =>
  get(`/api/reports/teacher/week/donut?teacherId=${teacherId}`);

// GET /api/reports/teacher/by-lesson?teacherId=
export const fetchLessonAttendance = (teacherId: number) =>
  get(`/api/reports/teacher/by-lesson?teacherId=${teacherId}`);

// GET /api/reports/teacher/status-stacked?teacherId=
export const fetchLessonStatusStacked = (teacherId: number) =>
  get(`/api/reports/teacher/status-stacked?teacherId=${teacherId}`);

// GET /api/reports/teacher/top-absentees?teacherId=&days=&top=
export const fetchTopAbsentees = (teacherId: number, days = 30, top = 5) =>
  get(`/api/reports/teacher/top-absentees?teacherId=${teacherId}&days=${days}&top=${top}`);

// GET /api/reports/student/summary?studentId=&days=
export const getStudentSummary = (studentId: number, days = 180) =>
  get(`/api/reports/student/summary?studentId=${studentId}&days=${days}`);

// GET /api/reports/student/by-lesson?studentId=&days=
export const getStudentByLessonPct = (studentId: number, days = 180) =>
  get(`/api/reports/student/by-lesson?studentId=${studentId}&days=${days}`);

// GET /api/reports/student/weekly?studentId=&weeks=
export const getStudentWeekly = (studentId: number, weeks = 6) =>
  get(`/api/reports/student/weekly?studentId=${studentId}&weeks=${weeks}`);