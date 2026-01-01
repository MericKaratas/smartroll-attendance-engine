// src/pages/student/Student.jsx
import React from 'react'
import { Routes, Route, Navigate } from 'react-router-dom'
import Subnav from '../../components/Subnav'

// Alt sayfalar
import StudentDashboard from './StudentDashboard'
import StudentSchedule from './StudentSchedule'
import StudentLessons from './StudentLessons'
import StudentAttendance from './StudentAttendance'

export default function Student(){
  return (
    <div className="container">
      {/* Yatay alt menü */}
      <Subnav
        items={[
          { to: 'dashboard',  label: 'Dashboard' },
          { to: 'schedule',   label: 'Schedule' },
          { to: 'lessons',    label: 'Lessons' },
          { to: 'attendance', label: 'Attendance' },
        ]}
      />

      {/* Alt rotalar */}
      <Routes>
        {/* Varsayılan: dashboard */}
        <Route index element={<Navigate to="dashboard" replace />} />

        <Route path="dashboard"  element={<StudentDashboard />} />
        <Route path="schedule"   element={<StudentSchedule />} />
        <Route path="lessons"    element={<StudentLessons />} />
        <Route path="attendance" element={<StudentAttendance />} />

        {/* Bilinmeyen alt rota → dashboard */}
        <Route path="*" element={<Navigate to="dashboard" replace />} />
      </Routes>
    </div>
  )
}
