import { get, post, del } from './http';

export type StudentDto = {
  username: string;
  name: string;
  department: string;
  year: number;
  semester: number;
  advisorUsername: string;
};

export const fetchStudents = () => 
  get('/api/students') as Promise<StudentDto[]>

export const fetchStudent = (studentId: string) =>
  get(`/api/students/${studentId}`) as Promise<StudentDto>

export const createStudent = (student: Omit<StudentDto, 'username'> & { username: string }) =>
  post('/api/students', student)

export const deleteStudent = (studentId: string) =>
  del(`/api/students/${studentId}`)

// GET /api/roster?lessonId=&sectionId=&q=
export const fetchRoster = (p: { lessonId?: number; sectionId?: number; q?: string }) =>
  get(`/api/roster?lessonId=${p.lessonId || ''}&sectionId=${p.sectionId || ''}&q=${encodeURIComponent(p.q || '')}`);

// POST /api/roster
export const addToRoster = (sectionId: number, studentNo: string) =>
  post('/api/roster', { sectionId, studentNo });

// DELETE /api/roster/{sectionId}/{studentId}
export const removeFromRoster = (sectionId: number, studentId: number) =>
  del(`/api/roster/${sectionId}/${studentId}`);

// POST /api/roster/import
export const importRoster = async (sectionId: number, file: File) => {
  const formData = new FormData();
  formData.append('sectionId', String(sectionId));
  formData.append('file', file);

  const res = await fetch('/api/roster/import', {
    method: 'POST',
    body: formData,
  });

  if (!res.ok) throw new Error('Import failed');
  return res.json();
};
