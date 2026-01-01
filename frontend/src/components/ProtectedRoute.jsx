import React from 'react'
import { Navigate, Outlet } from 'react-router-dom'

export default function ProtectedRoute({ allow = ['teacher','student'] }) {
  const token = localStorage.getItem('sr_token')
  const role  = localStorage.getItem('sr_role')

  if (!token || !role) {
    // oturum yok → login'e
    return <Navigate to="/login" replace />
  }
  if (!allow.includes(role)) {
    // rol izinsiz → kendi ana sayfasına yönlendir
    return <Navigate to={role === 'teacher' ? '/teacher/dashboard' : '/student/dashboard'} replace />
  }
  return <Outlet />
}
