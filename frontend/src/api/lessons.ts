import { get, post, del } from './http'

export type CourseDto = {
  id: string;
  name: string;
  code: string;
  repeatingSessionIds: string[];
}

export const fetchCourses = () => 
  get('/api/courses') as Promise<CourseDto[]>

export const fetchCourse = (courseId: string) =>
  get(`/api/courses/${courseId}`) as Promise<CourseDto>

export const addStudentToCourse = (courseId: string, studentUsername: string) =>
  post(`/api/courses/${courseId}/students/${studentUsername}`, {})

export const removeStudentFromCourse = (courseId: string, studentUsername: string) =>
  del(`/api/courses/${courseId}/students/${studentUsername}`)

export const addTeacherToCourse = (courseId: string, staffUsername: string) =>
  post(`/api/courses/${courseId}/teachers/${staffUsername}`, {})

export const removeTeacherFromCourse = (courseId: string, staffUsername: string) =>
  del(`/api/courses/${courseId}/teachers/${staffUsername}`)

// GET /api/lessons
export const fetchLessons = () => 
  get('/api/lessons');

// GET /api/lessons/{lessonId}/sections
export const fetchSections = (lessonId: number) =>
  get(`/api/lessons/${lessonId}/sections`);

// GET /api/students/{studentId}/lessons
export const fetchStudentLessons = (studentId: number) =>
  get(`/api/students/${studentId}/lessons`);

// GET /api/teachers/{teacherId}/lessons
export const fetchTeacherLessons = (teacherId: number) =>
  get(`/api/teachers/${teacherId}/lessons`);

// GET /api/teachers/{teacherId}/lesson-rosters
export const fetchTeacherLessonsWithRoster = (teacherId: number) =>
  get(`/api/teachers/${teacherId}/lesson-rosters`);