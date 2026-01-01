// src/api/auth.ts
import { post } from './http';


export type LoginPayload = { username: string; password: string };

export async function login(payload: LoginPayload) {
  const res = await post('/api/auth/login', payload);

  if (res.token) {
    localStorage.setItem('sr_token', res.token);
  }
  return res;
}


export type RegisterPayload = { username: string; password: string };

export async function register(payload: RegisterPayload) {
  return await post('/api/auth/register', payload);
}

export function logout() {
  localStorage.removeItem('sr_token');
  localStorage.removeItem('sr_role');
  localStorage.removeItem('sr_teacherId');
  localStorage.removeItem('sr_studentId');
  localStorage.removeItem('sr_display');
}
